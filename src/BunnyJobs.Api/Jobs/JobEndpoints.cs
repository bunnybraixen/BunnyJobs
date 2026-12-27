using BunnyJobs.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BunnyJobs.Api.Jobs;

public static class JobEndpoints
{
    private const int DefaultPageSize = 20;

    public static void MapJobEndpoints(this IEndpointRouteBuilder app)
    {
        var jobs = app.MapGroup("/api/jobs").WithTags("Jobs");
        jobs.MapGet("/", ListAsync).ProducesValidationProblem();
        jobs.MapGet("/{id:int}", GetAsync);
    }

    private static async Task<Ok<PagedResponse<JobSummary>>> ListAsync(
        [AsParameters] JobsRequest request, BunnyJobsDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var page = request.Page ?? 1;
        var pageSize = request.PageSize ?? DefaultPageSize;

        var query = db.JobOffers.WhereVisible(clock.GetUtcNow()).WhereMatches(request);

        var totalItems = await query.CountAsync(ct);
        var items = await query
            // El Id desempata: sin un orden estable una oferta podría repetirse entre páginas.
            .OrderByDescending(offer => offer.PublishedAt)
            .ThenByDescending(offer => offer.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            // Select trae solo estas columnas, así que no se lee la descripción.
            .Select(offer => new JobSummary(
                offer.Id, offer.Source, offer.Title, offer.Company, offer.Location,
                offer.WorkMode, offer.EmploymentType, offer.Seniority,
                offer.SalaryMin, offer.SalaryMax, offer.SalaryCurrency,
                offer.Technologies, offer.OriginalUrl, offer.PublishedAt))
            .ToListAsync(ct);

        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        return TypedResults.Ok(new PagedResponse<JobSummary>(items, page, pageSize, totalItems, totalPages));
    }

    private static async Task<Results<Ok<JobDetail>, NotFound>> GetAsync(
        int id, BunnyJobsDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var job = await db.JobOffers
            .WhereVisible(clock.GetUtcNow())
            .Where(offer => offer.Id == id)
            .Select(offer => new JobDetail(
                offer.Id, offer.Source, offer.Title, offer.Company, offer.Location,
                offer.WorkMode, offer.EmploymentType, offer.Seniority,
                offer.SalaryMin, offer.SalaryMax, offer.SalaryCurrency,
                offer.Technologies, offer.Description, offer.OriginalUrl,
                offer.PublishedAt, offer.FirstSeenAt, offer.LastSeenAt))
            .SingleOrDefaultAsync(ct);

        return job is null ? TypedResults.NotFound() : TypedResults.Ok(job);
    }
}
