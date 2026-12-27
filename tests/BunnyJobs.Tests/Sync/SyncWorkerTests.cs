using BunnyJobs.Core.Sources;
using BunnyJobs.Infrastructure.Persistence;
using BunnyJobs.Infrastructure.Sync;
using BunnyJobs.Tests.Persistence;
using BunnyJobs.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace BunnyJobs.Tests.Sync;

public class SyncWorkerTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task Si_una_fuente_falla_las_demas_se_sincronizan()
    {
        var allSucceeded = await SyncAllAsync(
            postgres.CreateDbContext,
            new FakeSource("con-falla") { Error = new HttpRequestException("Fuente caída") },
            new FakeSource("sana") { PublishedIds = ["a"] });

        Assert.False(allSucceeded);
        await using var db = postgres.CreateDbContext();
        var status = await db.SourceSyncs.ToDictionaryAsync(s => s.Source, s => s.Status);
        Assert.Equal(SyncStatus.Failed, status["con-falla"]);
        Assert.Equal(SyncStatus.Succeeded, status["sana"]);
        Assert.Equal("a", (await db.JobOffers.SingleAsync()).ExternalId);
    }

    [Fact]
    public async Task Sin_base_de_datos_el_worker_no_se_detiene()
    {
        var options = new DbContextOptionsBuilder<BunnyJobsDbContext>()
            .UseNpgsql("Host=127.0.0.1;Port=1;Timeout=1")
            .Options;

        Assert.False(await SyncAllAsync(() => new BunnyJobsDbContext(options), new FakeSource("sin-base")));
    }

    [Fact]
    public async Task Informa_si_se_sincronizaron_todas_las_fuentes()
    {
        Assert.True(await SyncAllAsync(postgres.CreateDbContext, new FakeSource("completa") { PublishedIds = [] }));
    }

    private static async Task<bool> SyncAllAsync(Func<BunnyJobsDbContext> createDbContext, params IJobSource[] sources)
    {
        var services = new ServiceCollection().AddLogging();
        services.AddSingleton(TimeProvider.System);
        services.AddScoped(_ => createDbContext());
        services.AddScoped<JobSynchronizer>();
        foreach (var source in sources)
        {
            services.AddSingleton(source);
        }

        await using var provider = services.BuildServiceProvider();
        using var worker = new SyncWorker(
            provider.GetRequiredService<IServiceScopeFactory>(),
            Options.Create(new SyncOptions()),
            NullLogger<SyncWorker>.Instance);

        return await worker.SyncAllAsync(CancellationToken.None);
    }
}
