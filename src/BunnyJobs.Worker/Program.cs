using BunnyJobs.Infrastructure;
using BunnyJobs.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJobSources(builder.Configuration);
builder.Services.AddHostedService<SyncWorker>();

var host = builder.Build();
host.Run();
