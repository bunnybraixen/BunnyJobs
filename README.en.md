# BunnyJobs

[Versión en español](README.md) · [![CI](https://github.com/bunnybraixen/BunnyJobs/actions/workflows/ci.yml/badge.svg)](https://github.com/bunnybraixen/BunnyJobs/actions/workflows/ci.yml)

A tech job aggregator that brings postings from several sources into a single
format, so they can be searched and filtered. I built it for my portfolio and
for my own search for junior roles in Chile and remote.

![Job list with seniority and work mode filters](docs/screenshot.png)

*Screenshot with fictional jobs.*

## What it does

- Fetches jobs from [Get on Board](https://www.getonbrd.com) through its public API, every 6 hours.
- Filters by text, seniority, work mode, technology and minimum salary.
- Shows the details and sends people to the original posting to apply.
- Works on phones, with light/dark mode, in Spanish or English.

## Architecture

```mermaid
flowchart LR
    gob[Get on Board API] --> worker
    worker[Worker<br>syncs every 6 hours] --> db[(PostgreSQL)]
    db --> api[API<br>ASP.NET Core]
    api --> web[Frontend<br>Vue 3]
    web --> person((Person))
    person -. applies on .-> posting[Original posting]
```

| Folder | Contents |
|---|---|
| `src/BunnyJobs.Core` | Models, interfaces and rules, with no dependencies |
| `src/BunnyJobs.Infrastructure` | EF Core, synchronization and source adapters |
| `src/BunnyJobs.Api` | HTTP API |
| `src/BunnyJobs.Worker` | Periodic synchronization |
| `tests/BunnyJobs.Tests` | xUnit tests |
| `web` | Vue 3, TypeScript and Vite |

Every source implements the same interface, so adding one does not change the rest:

```csharp
public interface IJobSource
{
    string Name { get; }
    Task<IReadOnlyList<JobOffer>> FetchAsync(CancellationToken ct);
}
```

## Running it

You only need Docker.

```bash
cp .env.example .env
```

Change `POSTGRES_PASSWORD` in `.env`, then:

```bash
docker compose up -d --build
```

Open <http://localhost:8080>. The first jobs appear in under a minute. On the
first run the Worker logs an error about `__EFMigrationsHistory`: this is
expected, because the database is still empty.

### Development

Requires .NET 10, Node 22 and Docker. The commands are for Bash; on Windows, use
WSL or Git Bash.

```bash
set -a; source .env; set +a
docker compose up -d --wait db
dotnet run --project src/BunnyJobs.Worker
```

In another terminal, after loading `.env` the same way:

```bash
dotnet run --project src/BunnyJobs.Api
```

And in a third one:

```bash
cd web && npm ci && npm run dev
```

The site runs at <http://localhost:5173>.

### Online demo

The guide to publish it on free plans is in [docs/demo.md](docs/demo.md) (in Spanish).

### Tests

```bash
dotnet test
```

```bash
cd web && npm test
```

The .NET tests need Docker because they use a real, temporary PostgreSQL. None
of them call the Get on Board API.

## API

| Endpoint | Description |
|---|---|
| `GET /api/jobs` | List with filters and pagination |
| `GET /api/jobs/{id}` | Details of one job |
| `GET /api/sources` | Status of each source's last synchronization |

Parameters for `/api/jobs`: `search`, `seniority`, `workMode`, `technology`,
`minSalary`, `page` and `pageSize` (50 at most). `seniority` and `workMode` can be
repeated. For example:
`/api/jobs?seniority=Junior&seniority=NoExperience&workMode=Remote`

## Technical decisions

- **All-or-nothing synchronization.** A job is marked inactive only if the source
  was read completely. An error halfway through changes nothing.
- **No duplicates.** A unique index on source and external id guarantees it in
  the database.
- **Isolated sources.** If one fails, the error is logged and the others go on.
- **Fresh data.** The API hides jobs not seen in the last 24 hours, even if the
  source is down.
- **Clean HTML.** Descriptions go through an allowlist of tags before being
  stored. A CSP policy in nginx is the second barrier against XSS.
- **Real PostgreSQL in tests.** EF Core's in-memory database does not handle
  arrays, `ILIKE` or unique indexes the same way.
- **No extra layers.** `DbContext` already works as a repository, and the project
  does not need MediatR, CQRS or microservices.

### Known limitations

- The Get on Board API does not report the currency. Gross monthly USD is
  assumed, which is what the postings on their site show.
- Search covers title, company and technologies, and is accent-sensitive.
- It is designed for a single Worker at a time.

## Roadmap

- **v0.2:** Greenhouse, Lever and Ashby, with a configurable list of companies
- **v0.3:** job alerts from Gmail, in private mode only
- **v0.4:** duplicates across sources and a score based on my profile
- **v0.5:** application tracking on a Kanban board

## Data usage

Jobs come from Get on Board and are used under its
[public API terms](https://www.getonbrd.com/about/tos#public-api-use).
BunnyJobs is an independent project, not affiliated with or endorsed by Get on
Board. It does not collect applications or CVs, charge anyone, or redistribute
the data.

## Author

BunnyBraixen
