var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Publica la especificación en /openapi/v1.json.
    app.MapOpenApi();
}

app.MapHealthChecks("/health");

app.Run();
