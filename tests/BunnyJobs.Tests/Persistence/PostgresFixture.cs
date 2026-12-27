using BunnyJobs.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace BunnyJobs.Tests.Persistence;

/// <summary>
/// Levanta un PostgreSQL temporal en Docker y le aplica las migraciones.
/// Se comparte entre los tests de una clase, como un fixture de pytest con scope="class".
/// </summary>
public class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        await using var db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    public BunnyJobsDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<BunnyJobsDbContext>()
            .UseNpgsql(_container.GetConnectionString())
            .Options);

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();
}
