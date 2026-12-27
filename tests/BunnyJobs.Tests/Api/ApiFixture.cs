using BunnyJobs.Tests.Persistence;
using BunnyJobs.Tests.Sync;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace BunnyJobs.Tests.Api;

/// <summary>API en memoria conectada a un PostgreSQL temporal y con el reloj detenido.</summary>
public class ApiFixture : PostgresFixture, IAsyncLifetime
{
    private WebApplicationFactory<Program>? _factory;

    public HttpClient Client { get; private set; } = null!;

    public new async Task InitializeAsync()
    {
        await base.InitializeAsync();
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
        {
            host.UseSetting("ConnectionStrings:BunnyJobs", ConnectionString);
            host.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(new FakeClock()));
        });
        Client = _factory.CreateClient();
        await SeedAsync();
    }

    public new async Task DisposeAsync()
    {
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        await base.DisposeAsync();
    }

    protected virtual Task SeedAsync() => Task.CompletedTask;
}
