using System.ComponentModel.DataAnnotations;

namespace BunnyJobs.Worker;

/// <summary>Configuración de la sección "Sync".</summary>
public class SyncOptions
{
    /// <summary>
    /// Tiempo entre sincronizaciones. Get on Board exige actualizar cada 24 horas;
    /// el máximo de 12 deja margen para que falle una sin incumplir.
    /// </summary>
    [Range(typeof(TimeSpan), "00:05:00", "12:00:00")]
    public TimeSpan Interval { get; set; } = TimeSpan.FromHours(6);

    /// <summary>
    /// Sincroniza una vez y termina, para que otro programa se encargue de repetirlo.
    /// Así lo ejecuta GitHub Actions en la demo.
    /// </summary>
    public bool RunOnce { get; set; }
}
