using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.DependencyInjection;
using CargaMasiva.Application.Common;
using CargaMasiva.Application.Mensajes;
using Microsoft.Extensions.DependencyInjection;

namespace CargaMasiva.Application.DependencyInjection;

public static class CargaMasivaApplicationExtensions
{
    /// <summary>Handlers, validadores y el manejador del mensaje carga.registrada. Los puertos los registra Infrastructure.</summary>
    public static IServiceCollection AddCargaMasivaApplication(this IServiceCollection services)
    {
        services.AddScoped<CargaRegistradaMessageHandler>();
        services.AddScoped<IMessageHandler<CargaRegistradaMensaje>>(sp => sp.GetRequiredService<CargaRegistradaMessageHandler>());
        services.AddScoped<IMessageExhaustedHandler<CargaRegistradaMensaje>>(sp => sp.GetRequiredService<CargaRegistradaMessageHandler>());
        return services.AddCqrs(typeof(CargaMasivaApplicationExtensions).Assembly);
    }
}
