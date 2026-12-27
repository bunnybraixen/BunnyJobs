using BunnyJobs.Core.Sources;
using BunnyJobs.Infrastructure.Sync;
using Microsoft.Extensions.Options;

namespace BunnyJobs.Worker;

/// <summary>Sincroniza todas las fuentes al iniciar y luego cada cierto intervalo.</summary>
public class SyncWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<SyncOptions> options,
    ILogger<SyncWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.Value.Interval);
        do
        {
            await SyncAllAsync(stoppingToken);
            logger.LogInformation("Próxima sincronización en {Interval}", options.Value.Interval);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    /// <summary>Devuelve <c>true</c> solo si se sincronizaron todas las fuentes.</summary>
    public async Task<bool> SyncAllAsync(CancellationToken ct)
    {
        // El Worker vive todo el tiempo, pero un DbContext debe durar poco. Un scope
        // equivale a una petición HTTP: al cerrarse libera los servicios que creó.
        await using var scope = scopeFactory.CreateAsyncScope();
        var allSucceeded = true;

        foreach (var source in scope.ServiceProvider.GetServices<IJobSource>())
        {
            await using var sourceScope = scopeFactory.CreateAsyncScope();
            var synchronizer = sourceScope.ServiceProvider.GetRequiredService<JobSynchronizer>();

            try
            {
                allSucceeded &= await synchronizer.SyncAsync(source, ct);
            }
            // Por ejemplo, si no hay conexión con la base. Sin esto se detendría el Worker.
            catch (Exception exception) when (!ct.IsCancellationRequested)
            {
                logger.LogError(exception, "{Source}: no se pudo registrar la sincronización", source.Name);
                allSucceeded = false;
            }
        }

        return allSucceeded;
    }
}
