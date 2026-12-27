namespace BunnyJobs.Infrastructure.Sources.GetOnBoard;

// Forma del JSON de GET /api/v0/categories/{id}/jobs, solo con los campos que se usan.
// Un parámetro sin "?" es obligatorio: si falta o es null, la lectura falla.

internal record JobsPage(List<JobResource> Data, PageMeta Meta);

internal record PageMeta(int TotalPages);

internal record JobResource(string Id, JobAttributes Attributes, JobLinks Links);

internal record JobLinks(string PublicUrl);

internal record JobAttributes(
    string Title,
    long PublishedAt,
    Relation<NamedResource> Company,
    Relation<List<NamedResource>> Tags,
    Relation<List<NamedResource>> LocationCities,
    Relation<List<NamedResource>> LocationTenants,
    Relation<List<NamedResource>> LocationRegions,
    Relation<KeyedResource?> Seniority,
    Relation<KeyedResource?> Modality,
    string? RemoteModality = null,
    int? MinSalary = null,
    int? MaxSalary = null,
    string? Projects = null,
    string? FunctionsHeadline = null,
    string? Functions = null,
    string? DescriptionHeadline = null,
    string? Description = null,
    string? DesirableHeadline = null,
    string? Desirable = null,
    string? BenefitsHeadline = null,
    string? Benefits = null);

internal record Relation<T>(T Data);

internal record NamedResource(NamedAttributes Attributes);

internal record NamedAttributes(string Name, string? Country = null);

internal record KeyedResource(KeyedAttributes Attributes);

internal record KeyedAttributes(string LocaleKey);
