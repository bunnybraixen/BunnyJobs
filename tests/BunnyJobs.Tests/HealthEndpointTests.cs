using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BunnyJobs.Tests;

// WebApplicationFactory levanta la API en memoria, como el TestClient de FastAPI.
public class HealthEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_responde_ok()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
