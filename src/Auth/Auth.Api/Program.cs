using System.Threading.RateLimiting;
using Auth.Api.Endpoints;
using Auth.Application.DependencyInjection;
using Auth.Infrastructure.DependencyInjection;
using BuildingBlocks.Web.DependencyInjection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Scalar.AspNetCore;

// Composition root: el único lugar que conoce todas las piezas y las conecta.
var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogJson();
builder.Services.AddBuildingBlocksWeb();
builder.Services.AddAuthApplication();
builder.Services.AddAuthInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();

// Freno contra fuerza bruta: máximo 10 intentos por minuto por IP en /auth/*.
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy(AuthEndpoints.PoliticaLimite, http => RateLimitPartition.GetFixedWindowLimiter(
        http.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();

app.UseBuildingBlocks();
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // /openapi/v1.json
    app.MapScalarApiReference();    // /scalar/v1 → interfaz para probar los endpoints
}

app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready") });
app.MapAuthEndpoints();

await app.Services.InicializarBaseDeDatosAsync(app.Lifetime.ApplicationStopping);
await app.RunAsync();

// Visible para las pruebas de integración (WebApplicationFactory<Program>).
public partial class Program;
