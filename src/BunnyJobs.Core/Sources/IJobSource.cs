using BunnyJobs.Core.Jobs;

namespace BunnyJobs.Core.Sources;

/// <summary>Adaptador de una fuente de empleos.</summary>
public interface IJobSource
{
    string Name { get; }

    /// <summary>
    /// Devuelve todas las ofertas publicadas. Si no puede obtenerlas completas debe
    /// lanzar una excepción: una lista parcial haría marcar ofertas vigentes como inactivas.
    /// </summary>
    Task<IReadOnlyList<JobOffer>> FetchAsync(CancellationToken ct);
}
