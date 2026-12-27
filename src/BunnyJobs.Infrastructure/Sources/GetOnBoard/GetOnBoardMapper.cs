using System.Net;
using System.Text;
using BunnyJobs.Core.Jobs;

namespace BunnyJobs.Infrastructure.Sources.GetOnBoard;

/// <summary>Convierte una oferta de Get on Board al formato común.</summary>
internal static class GetOnBoardMapper
{
    public static JobOffer ToJobOffer(JobResource job)
    {
        var data = job.Attributes;
        var hasSalary = data.MinSalary is not null || data.MaxSalary is not null;

        return new JobOffer
        {
            Source = GetOnBoardSource.SourceName,
            ExternalId = job.Id,
            Title = data.Title,
            Company = data.Company.Data.Attributes.Name,
            Location = MapLocation(data),
            WorkMode = MapWorkMode(data.RemoteModality),
            EmploymentType = MapEmploymentType(data.Modality.Data?.Attributes.LocaleKey),
            Seniority = MapSeniority(data.Seniority.Data?.Attributes.LocaleKey),
            SalaryMin = data.MinSalary,
            SalaryMax = data.MaxSalary,
            // La API no informa la moneda: es una inferencia, porque los avisos
            // del sitio muestran esos mismos montos en USD brutos al mes.
            SalaryCurrency = hasSalary ? "USD" : null,
            Technologies = data.Tags.Data.Select(tag => tag.Attributes.Name).Distinct().ToList(),
            Description = BuildDescription(data),
            OriginalUrl = ValidateUrl(job.Links.PublicUrl),
            PublishedAt = DateTimeOffset.FromUnixTimeSeconds(data.PublishedAt)
        };
    }

    /// <summary>
    /// Ciudades para lo presencial o híbrido; países y regiones para lo remoto restringido.
    /// Null si es remoto desde cualquier lugar.
    /// </summary>
    private static string? MapLocation(JobAttributes data)
    {
        var places = data.LocationCities.Data
            .Concat(data.LocationTenants.Data)
            .Concat(data.LocationRegions.Data)
            .Select(place => place.Attributes.Country is { } country
                ? $"{place.Attributes.Name}, {country}"
                : place.Attributes.Name)
            .ToList();

        return places.Count > 0 ? string.Join(" · ", places) : null;
    }

    // Un valor desconocido queda en null: es preferible a adivinar.
    // "temporarily_remote" no equivale a ninguna modalidad, así que también queda en null.
    private static WorkMode? MapWorkMode(string? value) => value switch
    {
        "no_remote" => WorkMode.OnSite,
        "hybrid" => WorkMode.Hybrid,
        "remote_local" or "fully_remote" => WorkMode.Remote,
        _ => null
    };

    private static EmploymentType? MapEmploymentType(string? value) => value switch
    {
        "full_time" => EmploymentType.FullTime,
        "part_time" => EmploymentType.PartTime,
        "freelance" => EmploymentType.Freelance,
        "internship" => EmploymentType.Internship,
        _ => null
    };

    private static Seniority? MapSeniority(string? value) => value switch
    {
        "no_experience" => Seniority.NoExperience,
        "junior" => Seniority.Junior,
        "semi_senior" => Seniority.SemiSenior,
        "senior" => Seniority.Senior,
        "expert" => Seniority.Expert,
        _ => null
    };

    /// <summary>Une las secciones del aviso en un solo HTML limpio.</summary>
    private static string BuildDescription(JobAttributes data)
    {
        var html = new StringBuilder();
        AppendSection(html, null, data.Projects);
        AppendSection(html, data.FunctionsHeadline, data.Functions);
        AppendSection(html, data.DescriptionHeadline, data.Description);
        AppendSection(html, data.DesirableHeadline, data.Desirable);
        AppendSection(html, data.BenefitsHeadline, data.Benefits);
        return JobHtmlSanitizer.Sanitize(html.ToString());
    }

    private static void AppendSection(StringBuilder html, string? headline, string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(headline))
        {
            // El título es texto plano, por eso se codifica en vez de insertarse como HTML.
            html.Append("<h3>").Append(WebUtility.HtmlEncode(headline)).Append("</h3>");
        }

        html.Append(body);
    }

    /// <summary>La URL termina en un enlace: se exige http(s) para impedir "javascript:".</summary>
    private static string ValidateUrl(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http"
            ? url
            : throw new InvalidOperationException($"Get on Board devolvió una URL no válida: {url}");
}
