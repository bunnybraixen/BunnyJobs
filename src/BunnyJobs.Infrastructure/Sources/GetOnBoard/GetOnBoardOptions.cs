using System.ComponentModel.DataAnnotations;

namespace BunnyJobs.Infrastructure.Sources.GetOnBoard;

/// <summary>Configuración de la sección "Sources:GetOnBoard".</summary>
public class GetOnBoardOptions
{
    /// <summary>Slugs de GET /api/v0/categories.</summary>
    [MinLength(1)]
    public string[] Categories { get; set; } = [];

    /// <summary>Pausa entre solicitudes. El límite es de 20 cada 5 segundos por IP.</summary>
    public TimeSpan RequestDelay { get; set; } = TimeSpan.FromMilliseconds(500);

    /// <summary>Espera antes del primer reintento; se duplica en cada uno.</summary>
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(2);
}
