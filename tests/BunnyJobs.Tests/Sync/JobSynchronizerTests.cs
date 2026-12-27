using BunnyJobs.Core.Jobs;
using BunnyJobs.Core.Sources;
using BunnyJobs.Infrastructure.Sync;
using BunnyJobs.Tests.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace BunnyJobs.Tests.Sync;

public class JobSynchronizerTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    // xUnit crea una instancia por test: cada uno usa su propia fuente y no ve datos de otros.
    private readonly FakeSource _source = new($"fuente-{Guid.NewGuid()}");
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Guarda_las_ofertas_nuevas()
    {
        _source.PublishedIds = ["a", "b"];

        await SyncAsync();

        var offers = await GetOffersAsync();
        Assert.Equal(["a", "b"], offers.Keys.Order());
        Assert.All(offers.Values, offer =>
        {
            Assert.True(offer.IsActive);
            Assert.Equal(_clock.Now, offer.FirstSeenAt);
            Assert.Equal(_clock.Now, offer.LastSeenAt);
        });

        var sync = await GetSyncAsync();
        Assert.Equal(SyncStatus.Succeeded, sync.Status);
        Assert.Equal(2, sync.OfferCount);
        Assert.Equal(_clock.Now, sync.LastSucceededAt);
    }

    [Fact]
    public async Task Actualiza_sin_duplicar_y_conserva_la_primera_vez_vista()
    {
        _source.PublishedIds = ["a"];
        await SyncAsync();
        var firstTime = _clock.Now;

        _clock.Now = firstTime.AddHours(6);
        _source.Title = "Cargo corregido";
        await SyncAsync();

        var offer = Assert.Single(await GetOffersAsync()).Value;
        Assert.Equal("Cargo corregido", offer.Title);
        Assert.Equal(firstTime, offer.FirstSeenAt);
        Assert.Equal(_clock.Now, offer.LastSeenAt);
    }

    [Fact]
    public async Task Marca_inactivas_las_que_ya_no_aparecen_y_las_reactiva_si_vuelven()
    {
        _source.PublishedIds = ["a", "b"];
        await SyncAsync();
        var firstTime = _clock.Now;

        _clock.Now = firstTime.AddHours(6);
        _source.PublishedIds = ["a"];
        await SyncAsync();

        var offers = await GetOffersAsync();
        Assert.True(offers["a"].IsActive);
        Assert.False(offers["b"].IsActive);
        Assert.Equal(firstTime, offers["b"].LastSeenAt);

        _source.PublishedIds = ["a", "b"];
        await SyncAsync();

        Assert.True((await GetOffersAsync())["b"].IsActive);
    }

    [Fact]
    public async Task Si_la_fuente_falla_no_toca_las_ofertas_y_registra_el_error()
    {
        _source.PublishedIds = ["a"];
        await SyncAsync();
        var lastSuccess = _clock.Now;

        _clock.Now = lastSuccess.AddHours(6);
        _source.Error = new HttpRequestException("Fuente caída");
        await SyncAsync();

        var offer = Assert.Single(await GetOffersAsync()).Value;
        Assert.True(offer.IsActive);
        Assert.Equal(lastSuccess, offer.LastSeenAt);

        var sync = await GetSyncAsync();
        Assert.Equal(SyncStatus.Failed, sync.Status);
        Assert.Equal("Fuente caída", sync.Error);
        Assert.Equal(_clock.Now, sync.FinishedAt);
        Assert.Equal(lastSuccess, sync.LastSucceededAt);
    }

    [Fact]
    public async Task Si_falla_el_guardado_no_queda_nada_a_medias()
    {
        _source.PublishedIds = ["a", "b"];
        await SyncAsync();

        // "c" repetida viola el índice único al guardar; "b" se habría marcado inactiva.
        _source.PublishedIds = ["a", "c", "c"];
        await SyncAsync();

        var offers = await GetOffersAsync();
        Assert.Equal(["a", "b"], offers.Keys.Order());
        Assert.True(offers["b"].IsActive);
        Assert.Equal(SyncStatus.Failed, (await GetSyncAsync()).Status);
    }

    [Fact]
    public async Task Un_timeout_de_la_fuente_cuenta_como_falla()
    {
        // HttpClient informa los timeouts con esta excepción, igual que una cancelación.
        _source.Error = new TaskCanceledException("Tiempo agotado");

        await SyncAsync();

        Assert.Equal(SyncStatus.Failed, (await GetSyncAsync()).Status);
    }

    [Fact]
    public async Task No_afecta_las_ofertas_de_otras_fuentes()
    {
        _source.PublishedIds = ["a"];
        await SyncAsync();

        var other = new FakeSource($"fuente-{Guid.NewGuid()}") { PublishedIds = ["z"] };
        await SyncAsync(other);

        Assert.True((await GetOffersAsync())["a"].IsActive);
    }

    private async Task SyncAsync(IJobSource? source = null)
    {
        await using var db = postgres.CreateDbContext();
        await new JobSynchronizer(db, _clock, NullLogger<JobSynchronizer>.Instance)
            .SyncAsync(source ?? _source, CancellationToken.None);
    }

    private async Task<Dictionary<string, JobOffer>> GetOffersAsync()
    {
        await using var db = postgres.CreateDbContext();
        return await db.JobOffers.Where(o => o.Source == _source.Name).ToDictionaryAsync(o => o.ExternalId);
    }

    private async Task<SourceSync> GetSyncAsync()
    {
        await using var db = postgres.CreateDbContext();
        return await db.SourceSyncs.SingleAsync(s => s.Source == _source.Name);
    }
}
