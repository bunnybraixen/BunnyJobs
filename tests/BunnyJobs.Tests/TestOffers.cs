using BunnyJobs.Core.Jobs;

namespace BunnyJobs.Tests;

public static class TestOffers
{
    public static readonly DateTimeOffset Now = new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);

    /// <summary>Crea una oferta ficticia solo con los datos obligatorios.</summary>
    public static JobOffer Create(string source, string externalId) => new()
    {
        Source = source,
        ExternalId = externalId,
        Title = "Desarrollador/a .NET",
        Company = "Empresa Ficticia",
        Description = "<p>Descripción de prueba</p>",
        OriginalUrl = $"https://example.com/jobs/{externalId}",
        PublishedAt = Now,
        FirstSeenAt = Now,
        LastSeenAt = Now
    };
}
