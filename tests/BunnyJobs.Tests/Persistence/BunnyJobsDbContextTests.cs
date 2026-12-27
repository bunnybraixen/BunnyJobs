using BunnyJobs.Core.Jobs;
using BunnyJobs.Core.Sources;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BunnyJobs.Tests.Persistence;

public class BunnyJobsDbContextTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    private static readonly DateTimeOffset Now = new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Las_migraciones_estan_al_dia_con_el_modelo()
    {
        using var db = postgres.CreateDbContext();

        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task Guarda_y_lee_una_oferta_completa()
    {
        var offer = CreateOffer("fuente-a", "completa");
        offer.Location = "Santiago, Chile";
        offer.WorkMode = WorkMode.Hybrid;
        offer.EmploymentType = EmploymentType.FullTime;
        offer.Seniority = Seniority.Junior;
        offer.SalaryMin = 1000;
        offer.SalaryMax = 1500;
        offer.SalaryCurrency = "USD";
        offer.Technologies = ["C#", "PostgreSQL"];
        await SaveAsync(offer);

        // Un contexto nuevo obliga a leer desde la base y no desde la memoria.
        await using var db = postgres.CreateDbContext();
        var saved = await db.JobOffers.SingleAsync(o => o.Id == offer.Id);

        Assert.Equivalent(offer, saved, strict: true);
    }

    [Fact]
    public async Task Los_datos_opcionales_pueden_faltar()
    {
        var offer = CreateOffer("fuente-a", "minima");
        await SaveAsync(offer);

        await using var db = postgres.CreateDbContext();
        var saved = await db.JobOffers.SingleAsync(o => o.Id == offer.Id);

        Assert.Null(saved.SalaryMin);
        Assert.Null(saved.Seniority);
        Assert.Empty(saved.Technologies);
        Assert.True(saved.IsActive);
    }

    [Fact]
    public async Task Rechaza_la_misma_oferta_dos_veces()
    {
        await SaveAsync(CreateOffer("fuente-a", "repetida"));

        var error = await Assert.ThrowsAsync<DbUpdateException>(
            () => SaveAsync(CreateOffer("fuente-a", "repetida")));

        var postgresError = Assert.IsType<PostgresException>(error.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, postgresError.SqlState);
    }

    [Fact]
    public async Task Dos_fuentes_pueden_usar_el_mismo_id_externo()
    {
        await SaveAsync(CreateOffer("fuente-a", "compartido"));
        await SaveAsync(CreateOffer("fuente-b", "compartido"));

        await using var db = postgres.CreateDbContext();
        Assert.Equal(2, await db.JobOffers.CountAsync(o => o.ExternalId == "compartido"));
    }

    [Fact]
    public async Task Guarda_el_estado_de_una_sincronizacion()
    {
        var sync = new SourceSync
        {
            Source = "fuente-a",
            Status = SyncStatus.Failed,
            StartedAt = Now,
            FinishedAt = Now.AddMinutes(1),
            LastSucceededAt = Now.AddHours(-6),
            OfferCount = 42,
            Error = "Tiempo de espera agotado"
        };
        await SaveAsync(sync);

        await using var db = postgres.CreateDbContext();
        var saved = await db.SourceSyncs.SingleAsync(s => s.Source == "fuente-a");

        Assert.Equivalent(sync, saved, strict: true);
    }

    private async Task SaveAsync(object entity)
    {
        await using var db = postgres.CreateDbContext();
        db.Add(entity);
        await db.SaveChangesAsync();
    }

    private static JobOffer CreateOffer(string source, string externalId) => new()
    {
        Source = source,
        ExternalId = externalId,
        Title = "Desarrollador/a .NET",
        Company = "Empresa Ficticia",
        Description = "<p>Descripción de prueba</p>",
        OriginalUrl = $"https://example.com/jobs/{externalId}",
        PublishedAt = Now,
        FirstSeenAt = Now,
        LastSeenAt = Now
    };
}
