namespace BunnyJobs.Core.Jobs;

/// <summary>Oferta de empleo en el formato común a todas las fuentes.</summary>
public class JobOffer
{
    public int Id { get; set; }

    /// <summary>Junto con <see cref="ExternalId"/> identifica la oferta sin duplicados.</summary>
    public required string Source { get; set; }

    /// <summary>Identificador que la fuente le da a la oferta.</summary>
    public required string ExternalId { get; set; }

    public required string Title { get; set; }
    public required string Company { get; set; }
    public string? Location { get; set; }

    // Null significa que la fuente no informa el dato.
    public WorkMode? WorkMode { get; set; }
    public EmploymentType? EmploymentType { get; set; }
    public Seniority? Seniority { get; set; }

    /// <summary>Sueldo mensual mínimo, en la moneda <see cref="SalaryCurrency"/>.</summary>
    public int? SalaryMin { get; set; }

    /// <summary>Sueldo mensual máximo, en la moneda <see cref="SalaryCurrency"/>.</summary>
    public int? SalaryMax { get; set; }

    /// <summary>Código ISO 4217, por ejemplo USD o CLP.</summary>
    public string? SalaryCurrency { get; set; }

    public List<string> Technologies { get; set; } = [];

    /// <summary>HTML ya limpio: cada fuente debe sanitizarlo antes de crear la oferta.</summary>
    public required string Description { get; set; }

    /// <summary>Aviso original, adonde se envía a la persona para postular.</summary>
    public required string OriginalUrl { get; set; }

    public DateTimeOffset PublishedAt { get; set; }

    // Los siguientes datos los asigna la sincronización, no la fuente.
    public DateTimeOffset FirstSeenAt { get; set; }
    public DateTimeOffset LastSeenAt { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Copia los datos que publica la fuente. No cambia la identidad de la oferta
    /// ni los datos que asigna la sincronización.
    /// </summary>
    public void UpdateFrom(JobOffer published)
    {
        Title = published.Title;
        Company = published.Company;
        Location = published.Location;
        WorkMode = published.WorkMode;
        EmploymentType = published.EmploymentType;
        Seniority = published.Seniority;
        SalaryMin = published.SalaryMin;
        SalaryMax = published.SalaryMax;
        SalaryCurrency = published.SalaryCurrency;
        Technologies = published.Technologies;
        Description = published.Description;
        OriginalUrl = published.OriginalUrl;
        PublishedAt = published.PublishedAt;
    }
}
