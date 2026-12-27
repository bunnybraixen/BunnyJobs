using System.ComponentModel.DataAnnotations;
using BunnyJobs.Core.Jobs;

namespace BunnyJobs.Api.Jobs;

/// <summary>Parámetros de GET /api/jobs. Todos los filtros son opcionales y se combinan.</summary>
public class JobsRequest
{
    // Impide usar la API para descargar todas las ofertas de una vez.
    public const int MaxPageSize = 50;

    /// <summary>Palabras a buscar en el cargo, la empresa o las tecnologías.</summary>
    [MaxLength(100)]
    public string? Search { get; init; }

    /// <summary>Se puede repetir para aceptar varios: seniority=Junior&amp;seniority=NoExperience.</summary>
    public Seniority[]? Seniority { get; init; }

    /// <summary>También se puede repetir.</summary>
    public WorkMode[]? WorkMode { get; init; }

    /// <summary>Nombre exacto de la tecnología, sin distinguir mayúsculas.</summary>
    [MaxLength(100)]
    public string? Technology { get; init; }

    /// <summary>Excluye las ofertas que no informan sueldo.</summary>
    [Range(0, int.MaxValue)]
    public int? MinSalary { get; init; }

    [Range(1, 10_000)]
    public int? Page { get; init; }

    [Range(1, MaxPageSize)]
    public int? PageSize { get; init; }
}
