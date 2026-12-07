using BuildingBlocks.Application.Abstractions.Correlation;
using BuildingBlocks.Web.Correlation;
using BuildingBlocks.Web.ExceptionHandling;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace BuildingBlocks.Web.DependencyInjection;

public static class BuildingBlocksWebExtensions
{
    public const string SeccionRedesConfiables = "ForwardedHeaders:RedesConfiables";

    public static IServiceCollection AddBuildingBlocksWeb(this IServiceCollection services)
    {
        services.AddProblemDetails(o => o.CustomizeProblemDetails = ctx =>
            ctx.ProblemDetails.Extensions["correlationId"] =
                ctx.HttpContext.Response.Headers[CorrelationHeader.Name].ToString());
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddScoped<ICorrelationContext, CorrelationContext>();

        // Detrás del Gateway, la conexión llega desde la IP del Gateway. Si viene de una red confiable,
        // se toma la IP real del cliente del header X-Forwarded-For. De cualquier otra red se ignora
        // (si no, cualquiera podría inventarse una IP y saltarse los límites por IP). Lucho
        services.AddOptions<ForwardedHeadersOptions>().Configure<IConfiguration>((o, configuration) =>
        {
            o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            o.ForwardLimit = 1;
            foreach (var red in configuration.GetSection(SeccionRedesConfiables).Get<string[]>() ?? [])
            {
                o.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(red));
            }
        });

        return services;
    }

    public static WebApplication UseBuildingBlocks(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);
        app.UseForwardedHeaders();
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseExceptionHandler();
        app.UseSerilogRequestLogging();
        return app;
    }
}
