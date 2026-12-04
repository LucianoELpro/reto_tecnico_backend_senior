using BuildingBlocks.Application.Abstractions.Correlation;
using BuildingBlocks.Web.Correlation;
using BuildingBlocks.Web.ExceptionHandling;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace BuildingBlocks.Web.DependencyInjection;

public static class BuildingBlocksWebExtensions
{
    /// <summary>ProblemDetails, manejador global de excepciones y contexto de correlación.</summary>
    public static IServiceCollection AddBuildingBlocksWeb(this IServiceCollection services)
    {
        services.AddProblemDetails(o => o.CustomizeProblemDetails = ctx =>
            ctx.ProblemDetails.Extensions["correlationId"] =
                ctx.HttpContext.Response.Headers[CorrelationHeader.Name].ToString());
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddScoped<ICorrelationContext, CorrelationContext>();
        return services;
    }

    /// <summary>Orden importa: correlación primero, para que todo lo demás ya tenga el id.</summary>
    public static WebApplication UseBuildingBlocks(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseExceptionHandler();
        app.UseSerilogRequestLogging();
        return app;
    }
}
