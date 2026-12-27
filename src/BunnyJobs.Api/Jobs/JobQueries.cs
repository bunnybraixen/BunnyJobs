using BunnyJobs.Core.Jobs;
using Microsoft.EntityFrameworkCore;

namespace BunnyJobs.Api.Jobs;

/// <summary>
/// Filtros de ofertas. Un IQueryable todavía no consulta la base: cada método agrega
/// una condición y EF Core genera un solo SQL, con parámetros, al pedir los resultados.
/// </summary>
public static class JobQueries
{
    /// <summary>
    /// Get on Board exige retirar en 24 horas lo que ya no esté publicado. Si una fuente
    /// lleva más tiempo sin responder no se puede saber, así que sus ofertas se ocultan.
    /// </summary>
    private static readonly TimeSpan MaxAge = TimeSpan.FromHours(24);

    private const string LikeEscape = @"\";

    public static IQueryable<JobOffer> WhereVisible(this IQueryable<JobOffer> offers, DateTimeOffset now)
    {
        var oldest = now - MaxAge;
        return offers.Where(offer => offer.IsActive && offer.LastSeenAt >= oldest);
    }

    public static IQueryable<JobOffer> WhereMatches(this IQueryable<JobOffer> offers, JobsRequest request)
    {
        // Cada palabra debe aparecer en alguno de los campos.
        var words = request.Search?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? [];
        foreach (var word in words)
        {
            var pattern = $"%{EscapeLike(word)}%";
            offers = offers.Where(offer =>
                EF.Functions.ILike(offer.Title, pattern, LikeEscape) ||
                EF.Functions.ILike(offer.Company, pattern, LikeEscape) ||
                offer.Technologies.Any(technology => EF.Functions.ILike(technology, pattern, LikeEscape)));
        }

        if (request.Seniority is { Length: > 0 } seniorities)
        {
            offers = offers.Where(offer =>
                offer.Seniority != null && seniorities.Contains(offer.Seniority.Value));
        }

        if (request.WorkMode is { Length: > 0 } workModes)
        {
            offers = offers.Where(offer =>
                offer.WorkMode != null && workModes.Contains(offer.WorkMode.Value));
        }

        if (!string.IsNullOrWhiteSpace(request.Technology))
        {
            var pattern = EscapeLike(request.Technology.Trim());
            offers = offers.Where(offer =>
                offer.Technologies.Any(technology => EF.Functions.ILike(technology, pattern, LikeEscape)));
        }

        if (request.MinSalary is { } minSalary)
        {
            // Basta con que el máximo del rango alcance lo pedido.
            offers = offers.Where(offer => (offer.SalaryMax ?? offer.SalaryMin) >= minSalary);
        }

        return offers;
    }

    /// <summary>% y _ son comodines de LIKE: se escapan para buscarlos como texto.</summary>
    private static string EscapeLike(string text) =>
        text.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
}
