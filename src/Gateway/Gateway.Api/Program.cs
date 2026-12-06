using BuildingBlocks.Web.DependencyInjection;
using Gateway.Api.DependencyInjection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

// Puerta única: el cliente solo conoce esta URL; el Gateway decide a qué servicio va cada ruta.
var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogJson();
builder.Services.AddBuildingBlocksWeb();
builder.Services.AddAutenticacionJwt(builder.Configuration);
builder.Services.AddLimites();
builder.Services.AddProxy(builder.Configuration);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseBuildingBlocks();      // IP real, correlation id, errores y log de cada petición
app.UseAuthentication();      // lee el token (si viene) para saber quién es el usuario
app.UseRateLimiter();         // frena antes de autorizar: también cuenta las peticiones sin token
app.UseAuthorization();       // rutas protegidas: sin token válido → 401

app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready");
app.MapReverseProxy();

await app.RunAsync();

// Visible para las pruebas de integración (WebApplicationFactory<Program>).
public partial class Program;
