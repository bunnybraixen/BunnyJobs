# BunnyJobs

[English version](README.en.md) · [![CI](https://github.com/bunnybraixen/BunnyJobs/actions/workflows/ci.yml/badge.svg)](https://github.com/bunnybraixen/BunnyJobs/actions/workflows/ci.yml)

Agregador de empleos tech que reúne ofertas de varias fuentes en un solo
formato, para buscarlas y filtrarlas. Lo hice para mi portafolio y para mi
propia búsqueda de trabajo junior en Chile y remoto.

![Lista de ofertas con filtros de seniority y modalidad](docs/screenshot.png)

*Captura con ofertas ficticias.*

## Qué hace

- Trae las ofertas de [Get on Board](https://www.getonbrd.com) mediante su API pública, cada 6 horas.
- Filtra por texto, seniority, modalidad, tecnología y sueldo mínimo.
- Muestra el detalle y envía a postular al aviso original.
- Se adapta al teléfono, con modo claro/oscuro y en español o inglés.

## Arquitectura

```mermaid
flowchart LR
    gob[API de Get on Board] --> worker
    worker[Worker<br>sincroniza cada 6 horas] --> db[(PostgreSQL)]
    db --> api[API<br>ASP.NET Core]
    api --> web[Frontend<br>Vue 3]
    web --> persona((Persona))
    persona -. postula en .-> aviso[Aviso original]
```

| Carpeta | Contenido |
|---|---|
| `src/BunnyJobs.Core` | Modelos, interfaces y reglas, sin dependencias |
| `src/BunnyJobs.Infrastructure` | EF Core, sincronización y adaptadores de fuentes |
| `src/BunnyJobs.Api` | API HTTP |
| `src/BunnyJobs.Worker` | Sincronización periódica |
| `tests/BunnyJobs.Tests` | Tests con xUnit |
| `web` | Vue 3, TypeScript y Vite |

Cada fuente implementa la misma interfaz, así que agregar una no cambia el resto:

```csharp
public interface IJobSource
{
    string Name { get; }
    Task<IReadOnlyList<JobOffer>> FetchAsync(CancellationToken ct);
}
```

## Cómo ejecutarlo

Solo necesitas Docker.

```bash
cp .env.example .env
```

Cambia `POSTGRES_PASSWORD` en `.env` y luego:

```bash
docker compose up -d --build
```

Abre <http://localhost:8080>. Las primeras ofertas aparecen en menos de un
minuto. La primera vez, el Worker registra un error sobre
`__EFMigrationsHistory`: es normal, porque la base todavía está vacía.

### Para desarrollar

Requiere .NET 10, Node 22 y Docker. Los comandos son para Bash; en Windows, usa
WSL o Git Bash.

```bash
set -a; source .env; set +a
docker compose up -d --wait db
dotnet run --project src/BunnyJobs.Worker
```

En otra terminal, después de cargar `.env` de la misma forma:

```bash
dotnet run --project src/BunnyJobs.Api
```

Y en una tercera:

```bash
cd web && npm ci && npm run dev
```

El sitio queda en <http://localhost:5173>.

### Demo en línea

La guía para publicarla con planes gratuitos está en [docs/demo.md](docs/demo.md).

### Tests

```bash
dotnet test
```

```bash
cd web && npm test
```

Los de .NET necesitan Docker, porque usan un PostgreSQL real y temporal.
Ninguno llama a la API de Get on Board.

## API

| Endpoint | Descripción |
|---|---|
| `GET /api/jobs` | Lista con filtros y paginación |
| `GET /api/jobs/{id}` | Detalle de una oferta |
| `GET /api/sources` | Estado de la última sincronización de cada fuente |

Parámetros de `/api/jobs`: `search`, `seniority`, `workMode`, `technology`,
`minSalary`, `page` y `pageSize` (máximo 50). `seniority` y `workMode` se pueden
repetir. Por ejemplo:
`/api/jobs?seniority=Junior&seniority=NoExperience&workMode=Remote`

## Decisiones técnicas

- **Todo o nada al sincronizar.** Una oferta se marca inactiva solo si la fuente
  se leyó completa. Un error a mitad de camino no modifica nada.
- **Sin duplicados.** Un índice único por fuente e id externo lo garantiza en la
  base de datos.
- **Fuentes aisladas.** Si una falla, se registra el error y las demás siguen.
- **Datos vigentes.** La API oculta las ofertas que no se han visto en 24 horas,
  aunque la fuente esté caída.
- **HTML limpio.** Las descripciones pasan por una lista de etiquetas permitidas
  antes de guardarse. Una política CSP en nginx es la segunda barrera contra XSS.
- **PostgreSQL real en los tests.** La base en memoria de EF Core no soporta
  igual los arreglos, `ILIKE` ni los índices únicos.
- **Sin capas de más.** `DbContext` ya funciona como repositorio, y el proyecto
  no necesita MediatR, CQRS ni microservicios.

### Limitaciones conocidas

- La API de Get on Board no informa la moneda. Se asume USD bruto mensual, que
  es lo que muestran los avisos en su sitio.
- La búsqueda revisa cargo, empresa y tecnologías, y distingue tildes.
- Está pensado para un solo Worker a la vez.

## Roadmap

- **v0.2:** Greenhouse, Lever y Ashby, con una lista configurable de empresas
- **v0.3:** alertas de empleo desde Gmail, solo en modo privado
- **v0.4:** duplicados entre fuentes y puntaje según mi perfil
- **v0.5:** seguimiento de postulaciones en un Kanban

## Uso de los datos

Las ofertas provienen de Get on Board y se usan según sus
[condiciones de la API pública](https://www.getonbrd.com/about/tos#public-api-use).
BunnyJobs es un proyecto independiente, sin afiliación ni respaldo de Get on
Board. No recopila postulaciones ni CV, no cobra y no redistribuye los datos.

## Autor

BunnyBraixen
