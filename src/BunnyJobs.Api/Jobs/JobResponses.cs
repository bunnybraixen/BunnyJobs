using BunnyJobs.Core.Jobs;

namespace BunnyJobs.Api.Jobs;

/// <summary>Oferta en la lista, sin la descripción.</summary>
public record JobSummary(
    int Id,
    string Source,
    string Title,
    string Company,
    string? Location,
    WorkMode? WorkMode,
    EmploymentType? EmploymentType,
    Seniority? Seniority,
    int? SalaryMin,
    int? SalaryMax,
    string? SalaryCurrency,
    IReadOnlyList<string> Technologies,
    string OriginalUrl,
    DateTimeOffset PublishedAt);

/// <summary>Oferta completa. La descripción es HTML ya limpio.</summary>
public record JobDetail(
    int Id,
    string Source,
    string Title,
    string Company,
    string? Location,
    WorkMode? WorkMode,
    EmploymentType? EmploymentType,
    Seniority? Seniority,
    int? SalaryMin,
    int? SalaryMax,
    string? SalaryCurrency,
    IReadOnlyList<string> Technologies,
    string Description,
    string OriginalUrl,
    DateTimeOffset PublishedAt,
    DateTimeOffset FirstSeenAt,
    DateTimeOffset LastSeenAt);

public record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalItems, int TotalPages);
