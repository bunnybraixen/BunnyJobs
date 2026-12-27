using BunnyJobs.Infrastructure;
using BunnyJobs.Infrastructure.Persistence;
using BunnyJobs.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJobSources(builder.Configuration);

builder.Services.AddOptions<SyncOptions>()
    .Bind(builder.Configuration.GetSection("Sync"))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddHostedService<SyncWorker>();

using var host = builder.Build();

// Las aplica el Worker porque hay uno solo; con varias instancias de la API competirían entre sí.
await using (var scope = host.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<BunnyJobsDbContext>().Database.MigrateAsync();
}

if (host.Services.GetRequiredService<IOptions<SyncOptions>>().Value.RunOnce)
{
    var worker = ActivatorUtilities.CreateInstance<SyncWorker>(host.Services);
    // Un código distinto de cero indica la falla a quien ejecutó el programa.
    return await worker.SyncAllAsync(CancellationToken.None) ? 0 : 1;
}

await host.RunAsync();
return 0;
