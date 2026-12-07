using BuildingBlocks.Web.DependencyInjection;
using Gateway.Api.DependencyInjection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogJson();
builder.Services.AddBuildingBlocksWeb();
builder.Services.AddAutenticacionJwt(builder.Configuration);
builder.Services.AddLimites();
builder.Services.AddProxy(builder.Configuration);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseBuildingBlocks();
app.UseAuthentication();
app.UseRateLimiter();         // frena antes de autorizar: también cuenta las peticiones sin token Lucho
app.UseAuthorization();

app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready");
app.MapReverseProxy();

await app.RunAsync();

public partial class Program;
