using BuildingBlocks.Web.DependencyInjection;
using BuildingBlocks.Web.Security;
using Control.Api.Endpoints;
using Control.Application.DependencyInjection;
using Control.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http.Features;
using Scalar.AspNetCore;

// Composition root: el único lugar que conoce todas las piezas y las conecta.
var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogJson();
builder.Services.AddBuildingBlocksWeb();
builder.Services.AddControlApplication();
builder.Services.AddControlInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();

// Defensa en profundidad: aunque el Gateway ya validó el token, Control lo valida otra vez.
// Si alguien llega directo al servicio (saltándose el Gateway), igual se le exige.
builder.Services.AddJwtVerificacion(builder.Configuration);
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(CargasEndpoints.PoliticaSubir, p => p.RequireClaim(ClaimsDelToken.Permisos, CargasEndpoints.PoliticaSubir));

// Hasta 12 MB llega al validador (que rechaza con 400 lo que pase de 10 MB, con un mensaje claro).
// Más de 12 MB ni siquiera se lee: lo corta antes el Gateway con 413 (MaxRequestBodySize de la ruta).
const long LimiteCuerpo = 12 * 1024 * 1024;
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = LimiteCuerpo);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = LimiteCuerpo);

var app = builder.Build();

app.UseBuildingBlocks();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // /openapi/v1.json
    app.MapScalarApiReference();    // /scalar/v1 → interfaz para probar los endpoints
}

app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready") });
app.MapCargasEndpoints();

await app.Services.InicializarBaseDeDatosAsync(app.Lifetime.ApplicationStopping);
await app.RunAsync();

// Visible para las pruebas de integración (WebApplicationFactory<Program>).
public partial class Program;
