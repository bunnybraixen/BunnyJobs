using BunnyJobs.Core.Jobs;
using BunnyJobs.Core.Sources;
using Microsoft.EntityFrameworkCore;

namespace BunnyJobs.Infrastructure.Persistence;

/// <summary>Sesión con la base de datos, equivalente a la Session de SQLAlchemy.</summary>
public class BunnyJobsDbContext(DbContextOptions<BunnyJobsDbContext> options) : DbContext(options)
{
    public DbSet<JobOffer> JobOffers => Set<JobOffer>();
    public DbSet<SourceSync> SourceSyncs => Set<SourceSync>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobOffer>(offer =>
        {
            // La base de datos garantiza que no haya duplicados, aunque falle el código.
            offer.HasIndex(o => new { o.Source, o.ExternalId }).IsUnique();
            offer.Property(o => o.SalaryCurrency).HasMaxLength(3);
        });

        modelBuilder.Entity<SourceSync>().HasKey(s => s.Source);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Los enums se guardan como texto: se leen mejor en SQL y reordenarlos no altera los datos.
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
    }
}
