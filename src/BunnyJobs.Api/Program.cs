using System.Text.Json.Serialization;
using BunnyJobs.Api.Jobs;
using BunnyJobs.Api.Sources;
using BunnyJobs.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
// Aplica atributos como [Range] a los parámetros y responde 400 si no se cumplen.
builder.Services.AddValidation();
// Da a todos los errores el formato estándar application/problem+json.
builder.Services.AddProblemDetails();
// En desarrollo, un parámetro ilegible lanza una excepción (500); así responde 400 siempre.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    // Publica la especificación en /openapi/v1.json.
    app.MapOpenApi();
}

app.MapHealthChecks("/health");
app.MapJobEndpoints();
app.MapSourceEndpoints();

app.Run();
