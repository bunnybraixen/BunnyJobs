using BunnyJobs.Core.Sources;
using BunnyJobs.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BunnyJobs.Api.Sources;

/// <summary>
/// Estado de la última sincronización. No incluye el mensaje de error, que puede revelar
/// detalles internos: queda en la base de datos y en los logs del Worker.
/// </summary>
public record SourceStatus(
    string Name,
    SyncStatus Status,
    DateTimeOffset StartedAt,
    DateTimeOffset? FinishedAt,
    DateTimeOffset? LastSucceededAt,
    int OfferCount);

public static class SourceEndpoints
{
    public static void MapSourceEndpoints(this IEndpointRouteBuilder app) =>
        app.MapGet("/api/sources", ListAsync).WithTags("Sources");

    private static async Task<Ok<List<SourceStatus>>> ListAsync(BunnyJobsDbContext db, CancellationToken ct) =>
        TypedResults.Ok(await db.SourceSyncs
            .OrderBy(sync => sync.Source)
            .Select(sync => new SourceStatus(
                sync.Source, sync.Status, sync.StartedAt, sync.FinishedAt, sync.LastSucceededAt, sync.OfferCount))
            .ToListAsync(ct));
}
