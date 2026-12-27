# Imágenes de la API y del Worker. Se elige una con "target" en docker-compose.yml.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY global.json Directory.Build.props ./
COPY src/ src/
RUN dotnet publish src/BunnyJobs.Api -o /app/api \
 && dotnet publish src/BunnyJobs.Worker -o /app/worker

# Las imágenes finales no incluyen el SDK ni el código, y no se ejecutan como root.
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS worker
WORKDIR /app
COPY --from=build /app/worker .
USER $APP_UID
ENTRYPOINT ["dotnet", "BunnyJobs.Worker.dll"]

# Va al final porque es la imagen que se construye si no se indica "target", como en Render.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS api
WORKDIR /app
COPY --from=build /app/api .
USER $APP_UID
ENTRYPOINT ["dotnet", "BunnyJobs.Api.dll"]
