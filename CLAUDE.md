# BunnyJobs

Agregador de empleos tech: reúne ofertas de varias fuentes en un solo formato
para buscarlas y filtrarlas. Es un proyecto de portafolio: preferir código
simple y claro, fácil de defender en una entrevista.

**Estado:** v0.1 completa. El roadmap está en `README.md`.

## Comandos

Todo en Docker: `docker compose up -d --build` y abrir http://localhost:8080.

Para desarrollar:

```bash
cp .env.example .env                      # solo la primera vez; cambiar la clave
set -a; source .env; set +a               # en cada terminal: .NET no lee .env por sí solo
docker compose up -d --wait db            # solo PostgreSQL
dotnet tool restore                       # instala dotnet-ef
dotnet build
dotnet test                               # necesita Docker en ejecución
dotnet run --project src/BunnyJobs.Api    # http://localhost:5176/health
dotnet run --project src/BunnyJobs.Worker # aplica las migraciones y sincroniza

cd web
npm ci                                    # la primera vez
npm run dev                               # http://localhost:5173; necesita la API
npm run build                             # revisa los tipos y compila
npm test                                  # Vitest
```

Un solo test: `dotnet test --filter "FullyQualifiedName~HealthEndpointTests"`

Nueva migración, después de cambiar el modelo:

```bash
dotnet ef migrations add NombreDelCambio -p src/BunnyJobs.Infrastructure -s src/BunnyJobs.Api -o Persistence/Migrations
```

## Arquitectura

| Proyecto | Responsabilidad | Depende de |
|---|---|---|
| `src/BunnyJobs.Core` | Modelos, interfaces y reglas | nada |
| `src/BunnyJobs.Infrastructure` | EF Core y adaptadores de fuentes | Core |
| `src/BunnyJobs.Api` | API HTTP | Core, Infrastructure |
| `src/BunnyJobs.Worker` | Sincronización periódica | Core, Infrastructure |
| `tests/BunnyJobs.Tests` | Tests con xUnit | los proyectos que prueba |
| `web/` | Vue 3 + TypeScript + Vite | la API |

- Cada fuente es un adaptador que implementa `IJobSource`, en
  `Infrastructure/Sources/<Fuente>/`, y se registra en `AddJobSources`.
- Un adaptador devuelve la lista completa o lanza una excepción; nunca una
  lista parcial. También limpia el HTML con `JobHtmlSanitizer`.
- Si una fuente falla, se registra el error y las demás siguen.
- `JobSynchronizer` sincroniza una fuente en una sola transacción; `SyncWorker`
  las recorre al iniciar y cada `Sync:Interval` (6 horas; máximo 12).
- Demo: `docs/demo.md`. Con `Sync:RunOnce` el Worker sincroniza una vez y termina.
- Al agregar un campo a `JobOffer`, incluirlo también en `UpdateFrom`.
- API: `GET /api/jobs`, `GET /api/jobs/{id}` y `GET /api/sources`. Toda consulta
  de ofertas pasa por `WhereVisible`, que oculta las inactivas y las no vistas
  en 24 horas.
- Frontend: la URL guarda los filtros con los mismos nombres que la API, y Vite
  redirige `/api` a la API, así que no hay CORS. Los textos van en `src/i18n.ts`,
  en español e inglés; los colores, en las variables de `src/style.css`.
- El diseño sigue el de BunnyHub (https://github.com/bunnybraixen/bunnyhub):
  una columna, tarjetas y píldoras, violeta en claro y dorado en oscuro.
- Solo se marcan ofertas inactivas si la sincronización terminó completa y sin errores.
- No usar MediatR, CQRS, microservicios ni repositorios genéricos.

## Convenciones

- Código en inglés; comentarios y documentación en español.
- La configuración común de los `.csproj` está en `Directory.Build.props`.
  Los warnings cuentan como errores.
- Fechas en UTC (`DateTimeOffset` con offset cero); PostgreSQL rechaza otras.
- Un dato que la fuente no informa se guarda como `null`; no se adivina.
- Los sueldos se guardan como montos mensuales.
- Los tests de base de datos usan PostgreSQL real con Testcontainers, no la
  base en memoria de EF Core.
- Los tests nunca llaman a APIs reales: usan JSON guardados con la estructura
  real y contenido ficticio.
- GitHub Actions (`.github/workflows/ci.yml`) compila y prueba todo en cada push
  a `main` y en cada pull request.
- Nunca subir secretos: variables de entorno, documentadas en `.env.example`.
- No hacer commit ni push sin que la persona lo pida.

## Get on Board

- Especificación: https://www.getonbrd.com/doc/openapi.yaml
- Condiciones: https://www.getonbrd.com/about/tos#public-api-use (sección 7.1)
- No inventar endpoints ni campos: revisar la especificación.
- Se usa `GET /api/v0/categories/{id}/jobs`. En ese endpoint `page` y
  `expand[]` funcionan, pero la especificación solo los describe en general.
- La API no informa la moneda del sueldo: se infiere USD bruto mensual, que es
  lo que muestran los avisos del sitio.
- Límite actual: 20 solicitudes cada 5 segundos por IP; esperar ante un 429.
- Mostrar "Get on Board" como fuente y enlazar a `public_url`. Se postula allá;
  no recopilar postulaciones, CV ni datos de contacto.
- Mostrar cargo, empresa, sueldo, ubicación y condiciones sin cambios.
- Actualizar al menos cada 24 horas y retirar en ese plazo lo no publicado.
- No ofrecer los datos como dataset o feed, no entrenar modelos con ellos y no
  cobrar a quienes buscan empleo.
- No hacer scraping de LinkedIn ni de Computrabajo.
