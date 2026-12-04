using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Formatting.Compact;

namespace BuildingBlocks.Web.DependencyInjection;

public static class SerilogExtensions
{
    /// <summary>
    /// Logs en JSON por consola (lo que leen Docker y Kubernetes), con el CorrelationId
    /// y el nombre del servicio en cada línea. Niveles ajustables en la sección "Serilog" de la configuración.
    /// </summary>
    public static WebApplicationBuilder AddSerilogJson(this WebApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.AddSerilog((services, config) => config
            .ReadFrom.Configuration(builder.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Service", builder.Environment.ApplicationName)
            .WriteTo.Console(new RenderedCompactJsonFormatter()));

        return builder;
    }
}
