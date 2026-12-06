using BuildingBlocks.Web.DependencyInjection;
using CargaMasiva.Api.Endpoints;
using CargaMasiva.Application.DependencyInjection;
using CargaMasiva.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Scalar.AspNetCore;

// Composition root. Este servicio hace dos cosas: consume la cola carga_masiva (en segundo plano)
// y responde las consultas del resultado de cada carga.
var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogJson();
builder.Services.AddBuildingBlocksWeb();
builder.Services.AddCargaMasivaApplication();
builder.Services.AddCargaMasivaInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();

// Defensa en profundidad: también valida el token, aunque el Gateway ya lo hizo.
builder.Services.AddJwtVerificacion(builder.Configuration);
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseBuildingBlocks();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready") });
app.MapConsultasCargaEndpoints();

await app.Services.InicializarBaseDeDatosAsync(app.Lifetime.ApplicationStopping);
await app.RunAsync();

// Visible para las pruebas de integración (WebApplicationFactory<Program>).
public partial class Program;
