# BunnyJobs

Agregador de empleos tech: reúne ofertas de varias fuentes en un solo formato
para buscarlas y filtrarlas. Es un proyecto de portafolio: preferir código
simple y claro, fácil de defender en una entrevista.

**Estado:** etapa 1 de 7 de la v0.1 (base del proyecto).

## Comandos

```bash
cp .env.example .env                      # solo la primera vez; cambiar la clave
docker compose up -d --wait               # PostgreSQL
dotnet build
dotnet test
dotnet run --project src/BunnyJobs.Api    # http://localhost:5176/health
dotnet run --project src/BunnyJobs.Worker
```

Un solo test: `dotnet test --filter "FullyQualifiedName~HealthEndpointTests"`

## Arquitectura

| Proyecto | Responsabilidad | Depende de |
|---|---|---|
| `src/BunnyJobs.Core` | Modelos, interfaces y reglas | nada |
| `src/BunnyJobs.Infrastructure` | EF Core y adaptadores de fuentes | Core |
| `src/BunnyJobs.Api` | API HTTP | Core, Infrastructure |
| `src/BunnyJobs.Worker` | Sincronización periódica | Core, Infrastructure |
| `tests/BunnyJobs.Tests` | Tests con xUnit | los proyectos que prueba |
| `web/` (etapa 6) | Vue 3 + TypeScript + Vite | la API |

- Cada fuente es un adaptador que implementa `IJobSource`.
- Si una fuente falla, se registra el error y las demás siguen.
- Solo se marcan ofertas inactivas si la sincronización terminó completa y sin errores.
- No usar MediatR, CQRS, microservicios ni repositorios genéricos.

## Convenciones

- Código en inglés; comentarios y documentación en español.
- La configuración común de los `.csproj` está en `Directory.Build.props`.
  Los warnings cuentan como errores.
- Los tests nunca llaman a APIs reales: usan JSON guardados con la estructura
  real y contenido ficticio.
- Nunca subir secretos: variables de entorno, documentadas en `.env.example`.
- No hacer commit ni push sin que la persona lo pida.

## Get on Board

- Especificación: https://www.getonbrd.com/doc/openapi.yaml
- Condiciones: https://www.getonbrd.com/about/tos#public-api-use (sección 7.1)
- No inventar endpoints ni campos: revisar la especificación.
- Límite actual: 20 solicitudes cada 5 segundos por IP; esperar ante un 429.
- Mostrar "Get on Board" como fuente y enlazar a `public_url`. Se postula allá;
  no recopilar postulaciones, CV ni datos de contacto.
- Mostrar cargo, empresa, sueldo, ubicación y condiciones sin cambios.
- Actualizar al menos cada 24 horas y retirar en ese plazo lo no publicado.
- No ofrecer los datos como dataset o feed, no entrenar modelos con ellos y no
  cobrar a quienes buscan empleo.
- No hacer scraping de LinkedIn ni de Computrabajo.
