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
        await SyncAllAsync(
            postgres.CreateDbContext,
            new FakeSource("con-falla") { Error = new HttpRequestException("Fuente caída") },
            new FakeSource("sana") { PublishedIds = ["a"] });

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

        // El test pasa si no se lanza ninguna excepción.
        await SyncAllAsync(() => new BunnyJobsDbContext(options), new FakeSource("sin-base"));
    }

    private static async Task SyncAllAsync(Func<BunnyJobsDbContext> createDbContext, params IJobSource[] sources)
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

        await worker.SyncAllAsync(CancellationToken.None);
    }
}
