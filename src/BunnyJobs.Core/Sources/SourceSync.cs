namespace BunnyJobs.Core.Sources;

/// <summary>Estado de la última sincronización de una fuente (una fila por fuente).</summary>
public class SourceSync
{
    public required string Source { get; set; }
    public SyncStatus Status { get; set; }
    public DateTimeOffset StartedAt { get; set; }

    /// <summary>Null mientras la sincronización está en curso.</summary>
    public DateTimeOffset? FinishedAt { get; set; }

    /// <summary>Última vez que terminó bien; se conserva aunque después falle.</summary>
    public DateTimeOffset? LastSucceededAt { get; set; }

    /// <summary>Cantidad de ofertas recibidas la última vez que terminó bien.</summary>
    public int OfferCount { get; set; }

    public string? Error { get; set; }
}
