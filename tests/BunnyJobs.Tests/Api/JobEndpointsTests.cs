using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BunnyJobs.Core.Jobs;
using Microsoft.EntityFrameworkCore;

namespace BunnyJobs.Tests.Api;

public class JobsApiFixture : ApiFixture
{
    protected override async Task SeedAsync()
    {
        await using var db = CreateDbContext();
        db.AddRange(
            Offer("junior", 1, o =>
            {
                o.Title = "Desarrollador/a Backend Junior";
                o.Seniority = Seniority.Junior;
                o.WorkMode = WorkMode.Remote;
                o.Technologies = ["C#", "PostgreSQL"];
                (o.SalaryMin, o.SalaryMax, o.SalaryCurrency) = (1000, 1500, "USD");
            }),
            Offer("practica", 2, o =>
            {
                o.Title = "Práctica QA";
                o.Company = "Conejo_Labs";
                o.Seniority = Seniority.NoExperience;
                o.WorkMode = WorkMode.OnSite;
                o.Technologies = ["Selenium"];
            }),
            Offer("senior", 3, o =>
            {
                o.Title = "Backend Senior 100% remoto";
                o.Seniority = Seniority.Senior;
                o.WorkMode = WorkMode.Remote;
                o.Technologies = ["Java", "PostgreSQL"];
                (o.SalaryMin, o.SalaryMax, o.SalaryCurrency) = (3000, 4000, "USD");
            }),
            Offer("sin-datos", 4, o => o.Technologies = ["JavaScript"]),
            Offer("inactiva", 5, o => o.IsActive = false),
            Offer("vencida", 6, o => o.LastSeenAt = TestOffers.Now.AddHours(-25)));
        await db.SaveChangesAsync();
    }

    private static JobOffer Offer(string id, int daysAgo, Action<JobOffer> configure)
    {
        var offer = TestOffers.Create("fuente", id);
        offer.PublishedAt = TestOffers.Now.AddDays(-daysAgo);
        offer.OriginalUrl = id; // Permite reconocer cada oferta en la respuesta.
        configure(offer);
        return offer;
    }
}

public class JobEndpointsTests(JobsApiFixture api) : IClassFixture<JobsApiFixture>
{
    [Theory]
    [InlineData("", "junior,practica,senior,sin-datos")] // Las más nuevas primero, sin inactivas ni vencidas.
    [InlineData("search=BACKEND", "junior,senior")]
    [InlineData("search=backend postgres", "junior,senior")]
    [InlineData("search=backend java", "senior")]
    [InlineData("search=conejo", "practica")]
    [InlineData("search=100%25", "senior")] // %25 es "%": se busca como texto, no como comodín.
    [InlineData("search=_", "practica")]
    [InlineData("search=nada", "")]
    [InlineData("seniority=Junior", "junior")]
    [InlineData("seniority=Junior&seniority=NoExperience", "junior,practica")]
    [InlineData("workMode=Remote", "junior,senior")]
    [InlineData("technology=c%23", "junior")] // %23 es "#".
    [InlineData("technology=java", "senior")] // No incluye JavaScript.
    [InlineData("minSalary=1500", "junior,senior")]
    [InlineData("minSalary=1501", "senior")]
    [InlineData("search=backend&seniority=Junior&workMode=Remote&technology=postgresql&minSalary=1200", "junior")]
    public async Task Filtra_las_ofertas(string query, string expected)
    {
        var response = await api.Client.GetFromJsonAsync<JsonElement>($"/api/jobs?{query}");

        Assert.Equal(expected, Ids(response));
        Assert.Equal(expected.Split(',', StringSplitOptions.RemoveEmptyEntries).Length,
            response.GetProperty("totalItems").GetInt32());
    }

    [Theory]
    [InlineData(1, "junior,practica,senior")]
    [InlineData(2, "sin-datos")]
    [InlineData(3, "")]
    public async Task Pagina_los_resultados(int page, string expected)
    {
        var response = await api.Client.GetFromJsonAsync<JsonElement>($"/api/jobs?page={page}&pageSize=3");

        Assert.Equal(expected, Ids(response));
        Assert.Equal(page, response.GetProperty("page").GetInt32());
        Assert.Equal(4, response.GetProperty("totalItems").GetInt32());
        Assert.Equal(2, response.GetProperty("totalPages").GetInt32());
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("page=99999999")]
    [InlineData("pageSize=0")]
    [InlineData("pageSize=51")]
    [InlineData("minSalary=-1")]
    [InlineData("minSalary=mucho")]
    [InlineData("seniority=Jefe")]
    public async Task Rechaza_los_parametros_no_validos(string query)
    {
        var response = await api.Client.GetAsync($"/api/jobs?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task La_lista_no_incluye_la_descripcion_y_escribe_los_enums_como_texto()
    {
        var response = await api.Client.GetFromJsonAsync<JsonElement>("/api/jobs?pageSize=1");

        var offer = response.GetProperty("items")[0];
        Assert.False(offer.TryGetProperty("description", out _));
        Assert.Equal("Junior", offer.GetProperty("seniority").GetString());
        Assert.Equal("Remote", offer.GetProperty("workMode").GetString());
    }

    [Fact]
    public async Task Devuelve_el_detalle_de_una_oferta()
    {
        var offer = await api.Client.GetFromJsonAsync<JsonElement>($"/api/jobs/{await IdOfAsync("junior")}");

        Assert.Equal("Desarrollador/a Backend Junior", offer.GetProperty("title").GetString());
        Assert.Equal("<p>Descripción de prueba</p>", offer.GetProperty("description").GetString());
        Assert.Equal("fuente", offer.GetProperty("source").GetString());
    }

    [Theory]
    [InlineData("inactiva")]
    [InlineData("vencida")]
    [InlineData(null)]
    public async Task El_detalle_responde_404_si_la_oferta_no_esta_disponible(string? externalId)
    {
        var id = externalId is null ? int.MaxValue : await IdOfAsync(externalId);

        var response = await api.Client.GetAsync($"/api/jobs/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    private static string Ids(JsonElement response) => string.Join(',',
        response.GetProperty("items").EnumerateArray().Select(o => o.GetProperty("originalUrl").GetString()));

    private async Task<int> IdOfAsync(string externalId)
    {
        await using var db = api.CreateDbContext();
        return await db.JobOffers.Where(o => o.ExternalId == externalId).Select(o => o.Id).SingleAsync();
    }
}
