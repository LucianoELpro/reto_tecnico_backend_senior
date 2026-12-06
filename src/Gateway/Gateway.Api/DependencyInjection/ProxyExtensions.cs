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
            .AddTransforms(contexto =>
            {
                // Ida: el servicio recibe el mismo id que generó (o aceptó) el Gateway.
                contexto.AddRequestTransform(transformacion =>
                {
                    var correlationId = CorrelationIdDe(transformacion.HttpContext);
                    transformacion.ProxyRequest.Headers.Remove(CorrelationHeader.Name);
                    transformacion.ProxyRequest.Headers.TryAddWithoutValidation(CorrelationHeader.Name, correlationId);
                    return ValueTask.CompletedTask;
                });

                // Vuelta: YARP copia los headers del servicio y el id quedaría dos veces ("id, id").
                // Se deja uno solo, el del Gateway.
                contexto.AddResponseTransform(transformacion =>
                {
                    transformacion.HttpContext.Response.Headers[CorrelationHeader.Name] = CorrelationIdDe(transformacion.HttpContext);
                    return ValueTask.CompletedTask;
                });
            });

        return services;
    }

    private static string CorrelationIdDe(HttpContext http) =>
        http.RequestServices.GetRequiredService<ICorrelationContext>().CorrelationId;
}
