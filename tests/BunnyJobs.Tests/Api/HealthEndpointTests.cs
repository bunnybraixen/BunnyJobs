using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BunnyJobs.Tests.Api;

// WebApplicationFactory levanta la API en memoria, como el TestClient de FastAPI.
public class HealthEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_responde_ok()
    {
        // /health no consulta la base, pero la API exige una cadena de conexión para arrancar.
        var client = factory
            .WithWebHostBuilder(host => host.UseSetting("ConnectionStrings:BunnyJobs", "Host=no-se-usa"))
            .CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
