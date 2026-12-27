namespace BunnyJobs.Worker;

/// <summary>Proceso en segundo plano que sincronizará las fuentes de empleo.</summary>
public class SyncWorker(ILogger<SyncWorker> logger) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // La sincronización periódica se implementa en la etapa 4.
        logger.LogInformation("Worker iniciado; todavía no hay fuentes configuradas");
        return Task.CompletedTask;
    }
}
