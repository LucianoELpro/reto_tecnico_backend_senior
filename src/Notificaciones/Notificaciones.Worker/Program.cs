using BuildingBlocks.Web.DependencyInjection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Notificaciones.Application.DependencyInjection;
using Notificaciones.Infrastructure.DependencyInjection;

// Worker: consume la cola "notificaciones" y envía un correo por cada carga terminada.
var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogJson();
builder.Services.AddBuildingBlocksWeb();
builder.Services.AddNotificacionesApplication();
builder.Services.AddNotificacionesInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseBuildingBlocks();
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready") });

await app.Services.InicializarBaseDeDatosAsync(app.Lifetime.ApplicationStopping);
await app.RunAsync();
