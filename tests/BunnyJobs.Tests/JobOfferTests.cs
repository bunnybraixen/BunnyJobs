using BunnyJobs.Core.Jobs;

namespace BunnyJobs.Tests;

public class JobOfferTests
{
    // Datos que UpdateFrom no debe copiar.
    private static readonly string[] Preserved =
    [
        nameof(JobOffer.Id), nameof(JobOffer.Source), nameof(JobOffer.ExternalId),
        nameof(JobOffer.FirstSeenAt), nameof(JobOffer.LastSeenAt), nameof(JobOffer.IsActive)
    ];

    // Recorre las propiedades para avisar si se agrega una y se olvida en UpdateFrom.
    [Fact]
    public void UpdateFrom_copia_todo_lo_que_publica_la_fuente_y_nada_mas()
    {
        var published = new JobOffer
        {
            Id = 99, Source = "otra", ExternalId = "otro", Title = "Nuevo", Company = "Nueva",
            Location = "Santiago", WorkMode = WorkMode.Remote, EmploymentType = EmploymentType.PartTime,
            Seniority = Seniority.Junior, SalaryMin = 1, SalaryMax = 2, SalaryCurrency = "USD",
            Technologies = ["C#"], Description = "Nueva", OriginalUrl = "https://example.com/nueva",
            PublishedAt = TestOffers.Now.AddDays(1), FirstSeenAt = TestOffers.Now.AddDays(1),
            LastSeenAt = TestOffers.Now.AddDays(1), IsActive = false
        };
        var offer = TestOffers.Create("fuente", "id");
        var original = TestOffers.Create("fuente", "id");

        offer.UpdateFrom(published);

        foreach (var property in typeof(JobOffer).GetProperties())
        {
            var expected = Preserved.Contains(property.Name) ? original : published;
            Assert.Equal(property.GetValue(expected), property.GetValue(offer));
            Assert.NotEqual(property.GetValue(original), property.GetValue(published));
        }
    }
}
