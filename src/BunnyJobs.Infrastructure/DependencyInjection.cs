using BunnyJobs.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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

        return services.AddDbContext<BunnyJobsDbContext>(options => options.UseNpgsql(connectionString));
    }
}
