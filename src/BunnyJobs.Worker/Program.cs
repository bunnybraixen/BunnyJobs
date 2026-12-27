using BunnyJobs.Infrastructure;
using BunnyJobs.Infrastructure.Persistence;
using BunnyJobs.Worker;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJobSources(builder.Configuration);

builder.Services.AddOptions<SyncOptions>()
    .Bind(builder.Configuration.GetSection("Sync"))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddHostedService<SyncWorker>();

var host = builder.Build();

// Las aplica el Worker porque hay uno solo; con varias instancias de la API competirían entre sí.
await using (var scope = host.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<BunnyJobsDbContext>().Database.MigrateAsync();
}

await host.RunAsync();
