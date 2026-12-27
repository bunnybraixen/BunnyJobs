using System.Net;
using System.Text.Json;
using BunnyJobs.Core.Jobs;
using BunnyJobs.Core.Sources;
using BunnyJobs.Infrastructure;
using BunnyJobs.Infrastructure.Sources.GetOnBoard;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BunnyJobs.Tests.Sources;

public class GetOnBoardSourceTests
{
    private const string EmptyPage = """{"data":[],"meta":{"page":1,"per_page":120,"total_pages":1}}""";

    [Fact]
    public async Task Mapea_una_oferta_hibrida_con_sueldo()
    {
        var offer = await FetchOneAsync("dev-junior-ficticia");

        Assert.Equal("Get on Board", offer.Source);
        Assert.Equal("Desarrollador/a .NET Junior", offer.Title);
        Assert.Equal("Empresa Ficticia", offer.Company);
        Assert.Equal("Santiago, Chile", offer.Location);
        Assert.Equal(WorkMode.Hybrid, offer.WorkMode);
        Assert.Equal(EmploymentType.FullTime, offer.EmploymentType);
        Assert.Equal(Seniority.Junior, offer.Seniority);
        Assert.Equal(1000, offer.SalaryMin);
        Assert.Equal(1500, offer.SalaryMax);
        Assert.Equal("USD", offer.SalaryCurrency);
        Assert.Equal(["C#", "PostgreSQL"], offer.Technologies);
        Assert.Equal("https://www.getonbrd.com/jobs/dev-junior-ficticia", offer.OriginalUrl);
        Assert.Equal(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero), offer.PublishedAt);
        Assert.Equal(
            "<p>Empresa Ficticia crea software de prueba.</p>" +
            "<h3>Funciones</h3><ul><li>Desarrollar APIs</li></ul>" +
            "<h3>Requisitos</h3><p>Conocer C# y SQL.</p>",
            offer.Description);
    }

    [Fact]
    public async Task Lo_remoto_restringido_conserva_los_lugares_permitidos()
    {
        var offer = await FetchOneAsync("remoto-regional-ficticia");

        Assert.Equal(WorkMode.Remote, offer.WorkMode);
        Assert.Equal("México · Sudamérica", offer.Location);
        Assert.Null(offer.SalaryMin);
        Assert.Null(offer.SalaryCurrency);
    }

    [Fact]
    public async Task Lo_remoto_sin_restriccion_no_tiene_ubicacion()
    {
        var offer = await FetchOneAsync("remoto-global-ficticia");

        Assert.Equal(WorkMode.Remote, offer.WorkMode);
        Assert.Equal(EmploymentType.Internship, offer.EmploymentType);
        Assert.Equal(Seniority.NoExperience, offer.Seniority);
        Assert.Null(offer.Location);
    }

    [Fact]
    public async Task Los_valores_desconocidos_quedan_en_null()
    {
        var offer = await FetchOneAsync("valores-nuevos-ficticia");

        Assert.Null(offer.WorkMode);
        Assert.Null(offer.EmploymentType);
        Assert.Null(offer.Seniority);
    }

    [Fact]
    public async Task Limpia_el_html_peligroso()
    {
        var offer = await FetchOneAsync("remoto-global-ficticia");

        Assert.DoesNotContain("<script", offer.Description);
        Assert.DoesNotContain("onclick", offer.Description);
        Assert.DoesNotContain("javascript:", offer.Description);
        // El título malicioso se muestra como texto y no crea una etiqueta.
        Assert.DoesNotContain("<img", offer.Description);
        Assert.Contains("&lt;img", offer.Description);
        Assert.Contains(
            """<a href="https://example.com" target="_blank" rel="noopener noreferrer nofollow">esto otro</a>""",
            offer.Description);
    }

    [Fact]
    public async Task Recorre_todas_las_paginas_y_categorias_sin_repetir_ofertas()
    {
        var handler = new FakeHttpHandler((_, request) => FixtureFor(request));

        var offers = await CreateSource(handler, "programming", "cybersecurity").FetchAsync(default);

        Assert.Equal(4, offers.Count); // Ambas categorías devuelven las mismas cuatro ofertas.
        Assert.Equal(4, handler.Requests.Count);
        Assert.Equal("/api/v0/categories/programming/jobs", handler.Requests[0].AbsolutePath);
        Assert.Equal("/api/v0/categories/cybersecurity/jobs", handler.Requests[2].AbsolutePath);
        Assert.Contains("page=2", handler.Requests[1].Query);
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task Reintenta_los_errores_temporales(HttpStatusCode status)
    {
        var handler = new FakeHttpHandler((attempt, request) =>
            attempt == 1 ? new HttpResponseMessage(status) : FixtureFor(request));

        var offers = await CreateSource(handler).FetchAsync(default);

        Assert.Equal(4, offers.Count);
        Assert.Equal(3, handler.Requests.Count); // Una falla y dos páginas.
    }

    [Fact]
    public async Task Falla_si_se_agotan_los_reintentos()
    {
        var handler = new FakeHttpHandler((_, _) => new HttpResponseMessage(HttpStatusCode.InternalServerError));

        await Assert.ThrowsAsync<HttpRequestException>(() => CreateSource(handler).FetchAsync(default));

        Assert.Equal(4, handler.Requests.Count); // El intento original y tres reintentos.
    }

    [Fact]
    public async Task No_devuelve_una_lista_parcial_si_falla_una_pagina()
    {
        var handler = new FakeHttpHandler((_, request) => request.RequestUri!.Query.Contains("page=2")
            ? new HttpResponseMessage(HttpStatusCode.NotFound)
            : FixtureFor(request));

        await Assert.ThrowsAsync<HttpRequestException>(() => CreateSource(handler).FetchAsync(default));
    }

    [Fact]
    public async Task Falla_si_falta_un_campo_obligatorio()
    {
        var handler = new FakeHttpHandler((_, _) => FakeHttpHandler.Json("""{"data":[]}"""));

        await Assert.ThrowsAsync<JsonException>(() => CreateSource(handler).FetchAsync(default));
    }

    [Fact]
    public async Task Falla_si_no_llega_ninguna_oferta()
    {
        var handler = new FakeHttpHandler((_, _) => FakeHttpHandler.Json(EmptyPage));

        await Assert.ThrowsAsync<InvalidOperationException>(() => CreateSource(handler).FetchAsync(default));
    }

    [Fact]
    public async Task Rechaza_un_enlace_original_que_no_es_http()
    {
        var page = ReadFixture(1).Replace("https://www.getonbrd.com/jobs/dev-junior-ficticia", "javascript:alert(1)");
        var handler = new FakeHttpHandler((_, _) => FakeHttpHandler.Json(page));

        await Assert.ThrowsAsync<InvalidOperationException>(() => CreateSource(handler).FetchAsync(default));
    }

    private static async Task<JobOffer> FetchOneAsync(string externalId)
    {
        var handler = new FakeHttpHandler((_, request) => FixtureFor(request));
        var offers = await CreateSource(handler).FetchAsync(default);
        return offers.Single(offer => offer.ExternalId == externalId);
    }

    /// <summary>Usa el mismo registro que el Worker; solo cambia la red y acorta las esperas.</summary>
    private static IJobSource CreateSource(FakeHttpHandler handler, params string[] categories)
    {
        var settings = new Dictionary<string, string?>
        {
            ["Sources:GetOnBoard:RequestDelay"] = "00:00:00",
            ["Sources:GetOnBoard:RetryDelay"] = "00:00:00.001"
        };
        var slugs = categories.Length > 0 ? categories : ["programming"];
        for (var i = 0; i < slugs.Length; i++)
        {
            settings[$"Sources:GetOnBoard:Categories:{i}"] = slugs[i];
        }

        var services = new ServiceCollection();
        services.AddJobSources(new ConfigurationBuilder().AddInMemoryCollection(settings).Build());
        services.AddHttpClient<GetOnBoardSource>().ConfigurePrimaryHttpMessageHandler(() => handler);
        return services.BuildServiceProvider().GetRequiredService<IJobSource>();
    }

    private static HttpResponseMessage FixtureFor(HttpRequestMessage request) =>
        FakeHttpHandler.Json(ReadFixture(request.RequestUri!.Query.Contains("page=2") ? 2 : 1));

    private static string ReadFixture(int page) => File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "Sources", "Fixtures", $"getonboard-jobs-page-{page}.json"));
}
