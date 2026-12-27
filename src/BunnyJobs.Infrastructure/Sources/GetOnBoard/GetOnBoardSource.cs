using System.Net.Http.Json;
using System.Text.Json;
using BunnyJobs.Core.Jobs;
using BunnyJobs.Core.Sources;
using Microsoft.Extensions.Options;

namespace BunnyJobs.Infrastructure.Sources.GetOnBoard;

/// <summary>
/// Lee las ofertas publicadas en la API pública de Get on Board.
/// Especificación: https://www.getonbrd.com/doc/openapi.yaml
/// </summary>
public class GetOnBoardSource(HttpClient http, IOptions<GetOnBoardOptions> options) : IJobSource
{
    public const string SourceName = "Get on Board";

    private const int PageSize = 120; // Máximo que permite la API.

    // expand[] incluye los datos de cada relación; sin él solo llegan sus ids.
    private static readonly string Expand = string.Concat(
        new[]
        {
            "company", "tags", "seniority", "modality",
            "location_cities", "location_tenants", "location_regions"
        }.Select(relation => $"&expand%5B%5D={relation}"));

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        // Hacen fallar la lectura si falta un campo obligatorio, en vez de dejarlo en null.
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true
    };

    public string Name => SourceName;

    public async Task<IReadOnlyList<JobOffer>> FetchAsync(CancellationToken ct)
    {
        // Por id, porque una oferta puede repetirse si la lista cambia mientras se pagina.
        var offers = new Dictionary<string, JobOffer>();

        foreach (var category in options.Value.Categories)
        {
            var page = 1;
            int totalPages;
            do
            {
                var result = await GetPageAsync(category, page, ct);
                foreach (var job in result.Data)
                {
                    offers[job.Id] = GetOnBoardMapper.ToJobOffer(job);
                }

                totalPages = result.Meta.TotalPages;
                page++;
                await Task.Delay(options.Value.RequestDelay, ct);
            }
            while (page <= totalPages);
        }

        // Una respuesta vacía casi seguro es una falla, y desactivaría todas las ofertas.
        if (offers.Count == 0)
        {
            throw new InvalidOperationException("Get on Board no devolvió ninguna oferta.");
        }

        return offers.Values.ToList();
    }

    private async Task<JobsPage> GetPageAsync(string category, int page, CancellationToken ct)
    {
        var url = $"categories/{Uri.EscapeDataString(category)}/jobs" +
                  $"?per_page={PageSize}&page={page}&lang=es{Expand}";

        // Lanza una excepción si la respuesta no es exitosa.
        return await http.GetFromJsonAsync<JobsPage>(url, JsonOptions, ct)
            ?? throw new JsonException("Get on Board devolvió una respuesta vacía.");
    }
}
