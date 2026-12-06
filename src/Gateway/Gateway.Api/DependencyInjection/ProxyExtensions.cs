using BuildingBlocks.Application.Abstractions.Correlation;
using BuildingBlocks.Web.Correlation;
using Yarp.ReverseProxy.Transforms;

namespace Gateway.Api.DependencyInjection;

internal static class ProxyExtensions
{
    /// <summary>
    /// YARP con las rutas de la sección "ReverseProxy". A cada petición reenviada le pone el
    /// X-Correlation-Id de esta petición, para seguirla en los logs de todos los servicios.
    /// </summary>
    public static IServiceCollection AddProxy(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddReverseProxy()
            .LoadFromConfig(configuration.GetSection("ReverseProxy"))
            .AddTransforms(contexto => contexto.AddRequestTransform(transformacion =>
            {
                var correlationId = transformacion.HttpContext.RequestServices
                    .GetRequiredService<ICorrelationContext>().CorrelationId;

                transformacion.ProxyRequest.Headers.Remove(CorrelationHeader.Name);
                transformacion.ProxyRequest.Headers.TryAddWithoutValidation(CorrelationHeader.Name, correlationId);
                return ValueTask.CompletedTask;
            }));

        return services;
    }
}
