using BunnyJobs.Core.Sources;
using BunnyJobs.Infrastructure.Persistence;
using BunnyJobs.Infrastructure.Sources.GetOnBoard;
using BunnyJobs.Infrastructure.Sync;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

namespace BunnyJobs.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registra los servicios de infraestructura que comparten la API y el Worker.</summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("BunnyJobs");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Falta la variable de entorno ConnectionStrings__BunnyJobs. Revisa .env.example.");
        }

        // Se inyecta el reloj para poder controlarlo en los tests.
        services.AddSingleton(TimeProvider.System);

        return services.AddDbContext<BunnyJobsDbContext>(options => options.UseNpgsql(connectionString));
    }

    /// <summary>Registra las fuentes de empleo y su sincronización. Solo lo usa el Worker.</summary>
    public static IServiceCollection AddJobSources(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<GetOnBoardOptions>()
            .Bind(configuration.GetSection("Sources:GetOnBoard"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // IHttpClientFactory reutiliza las conexiones y entrega un HttpClient ya configurado.
        services
            .AddHttpClient<GetOnBoardSource>(http =>
            {
                http.BaseAddress = new Uri("https://www.getonbrd.com/api/v0/");
                // Límite final; también cubre la descarga del contenido.
                http.Timeout = TimeSpan.FromSeconds(100);
            })
            .AddStandardResilienceHandler()
            .Configure((resilience, provider) =>
            {
                // Reintenta errores de red, 408, 429 y 5xx, y respeta el encabezado Retry-After.
                resilience.Retry.MaxRetryAttempts = 3;
                resilience.Retry.Delay = provider
                    .GetRequiredService<IOptions<GetOnBoardOptions>>().Value.RetryDelay;
                resilience.AttemptTimeout.Timeout = TimeSpan.FromSeconds(20);
                resilience.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(90);
                // La librería exige al menos el doble del tiempo de cada intento.
                resilience.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(60);
            });

        services.AddScoped<JobSynchronizer>();
        services.AddTransient<IJobSource>(provider => provider.GetRequiredService<GetOnBoardSource>());

        return services;
    }
}
