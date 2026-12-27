# Publicar la demo

La demo usa planes gratuitos. Cada parte del `docker-compose.yml` tiene su reemplazo:

| Local | Demo |
|---|---|
| `web` (nginx) | Vercel, con `web/vercel.json` |
| `api` | Render, con `render.yaml` y el `Dockerfile` |
| `db` | Supabase |
| `worker` | GitHub Actions cada 6 horas, con `.github/workflows/sync-demo.yml` |

La contraseña de la base va solo en Render y en GitHub. Nunca en el código, en
un issue ni en un chat.

## 1. Base de datos en Supabase

1. Crea un proyecto en la región **East US (North Virginia)**, cerca de Render.
   Genera la contraseña solo con letras y números y guárdala.
2. En la configuración del proyecto, desactiva **Data API**. BunnyJobs se conecta
   directo a PostgreSQL, y así las tablas no quedan publicadas por otra vía.
3. Pulsa **Connect** y busca **Session pooler** (puerto 5432). La conexión directa
   no sirve aquí, porque usa IPv6.
4. Con esos datos arma la conexión en el formato de .NET, en una sola línea:

```text
Host=EL_HOST.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.TU_PROYECTO;Password=TU_CLAVE;SSL Mode=Require;Maximum Pool Size=5
```

## 2. Primera sincronización en GitHub

1. En el repo: **Settings → Secrets and variables → Actions → New repository secret**.
   Nombre: `DEMO_DATABASE`. Valor: la línea del paso 1.
2. En **Actions → Sincronizar demo**, pulsa **Run workflow**. Crea las tablas y trae
   las ofertas.

## 3. API en Render

1. **New → Blueprint**, conecta este repo y acepta el servicio `bunnyjobs-api`.
2. Cuando pida `ConnectionStrings__BunnyJobs`, pega la misma línea.
3. Al terminar, abre `https://bunnyjobs-api.onrender.com/api/sources`: debe mostrar
   Get on Board con estado `Succeeded`.

Si Render asigna otra dirección, cámbiala en `web/vercel.json`.

## 4. Sitio en Vercel

1. **Add New → Project** e importa este repo.
2. En **Root Directory** elige `web`. El resto se detecta solo.
3. Pulsa **Deploy** y abre la dirección que entrega.

## Límites de los planes gratuitos

- Render duerme la API tras 15 minutos sin visitas. La primera carga puede tardar
  cerca de un minuto, y el sitio lo avisa.
- GitHub desactiva los flujos programados tras 60 días sin actividad en el repo.
  Se reactivan en **Actions → Sincronizar demo**. Mientras tanto, la API oculta las
  ofertas a las 24 horas.
- Supabase pausa los proyectos sin uso durante una semana. La sincronización cada
  6 horas debería evitarlo.
