using BunnyJobs.Core.Sources;
using BunnyJobs.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BunnyJobs.Infrastructure.Sync;

/// <summary>Trae las ofertas de una fuente y deja la base de datos igual a lo publicado.</summary>
public class JobSynchronizer(BunnyJobsDbContext db, TimeProvider clock, ILogger<JobSynchronizer> logger)
{
    /// <summary>
    /// Si la fuente falla, registra el error, no modifica las ofertas guardadas y devuelve <c>false</c>.
    /// </summary>
    public async Task<bool> SyncAsync(IJobSource source, CancellationToken ct)
    {
        var sync = await MarkAsRunningAsync(source.Name, ct);

        try
        {
            await SaveOffersAsync(source, sync, ct);
            logger.LogInformation("{Source}: {Count} ofertas sincronizadas", source.Name, sync.OfferCount);
            return true;
        }
        // Si se está apagando el Worker no es una falla de la fuente: la excepción sigue su curso.
        catch (Exception exception) when (!ct.IsCancellationRequested)
        {
            logger.LogError(exception, "{Source}: falló la sincronización", source.Name);
            await MarkAsFailedAsync(source.Name, exception.Message, ct);
            return false;
        }
    }

    private async Task<SourceSync> MarkAsRunningAsync(string sourceName, CancellationToken ct)
    {
        var sync = await db.SourceSyncs.FindAsync([sourceName], ct);
        if (sync is null)
        {
            sync = new SourceSync { Source = sourceName };
            db.SourceSyncs.Add(sync);
        }

        sync.Status = SyncStatus.Running;
        sync.StartedAt = clock.GetUtcNow();
        sync.FinishedAt = null;
        sync.Error = null;
        await db.SaveChangesAsync(ct);
        return sync;
    }

    private async Task SaveOffersAsync(IJobSource source, SourceSync sync, CancellationToken ct)
    {
        // Lanza una excepción si la lista no está completa, así que lo que sigue no se ejecuta.
        var published = await source.FetchAsync(ct);

        var now = clock.GetUtcNow();
        var saved = await db.JobOffers
            .Where(offer => offer.Source == source.Name)
            .ToDictionaryAsync(offer => offer.ExternalId, ct);

        foreach (var offer in published)
        {
            // Remove saca la oferta del diccionario: al final solo quedan las que ya no aparecen.
            if (saved.Remove(offer.ExternalId, out var existing))
            {
                existing.UpdateFrom(offer);
                existing.LastSeenAt = now;
                existing.IsActive = true;
            }
            else
            {
                offer.FirstSeenAt = now;
                offer.LastSeenAt = now;
                db.JobOffers.Add(offer);
            }
        }

        foreach (var missing in saved.Values)
        {
            missing.IsActive = false;
        }

        sync.Status = SyncStatus.Succeeded;
        sync.FinishedAt = now;
        sync.LastSucceededAt = now;
        sync.OfferCount = published.Count;

        // Un solo SaveChanges es una transacción: se guarda todo o nada.
        await db.SaveChangesAsync(ct);
    }

    private async Task MarkAsFailedAsync(string sourceName, string error, CancellationToken ct)
    {
        // Descarta los cambios que quedaron a medias en memoria.
        db.ChangeTracker.Clear();

        var sync = await db.SourceSyncs.SingleAsync(s => s.Source == sourceName, ct);
        sync.Status = SyncStatus.Failed;
        sync.FinishedAt = clock.GetUtcNow();
        sync.Error = error;
        await db.SaveChangesAsync(ct);
    }
}
