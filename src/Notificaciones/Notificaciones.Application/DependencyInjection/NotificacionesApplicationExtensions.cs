using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Notificaciones.Application.Common;
using Notificaciones.Application.Mensajes;
using Notificaciones.Application.Plantillas;

namespace Notificaciones.Application.DependencyInjection;

public static class NotificacionesApplicationExtensions
{
    public static IServiceCollection AddNotificacionesApplication(this IServiceCollection services)
    {
        services.AddSingleton<IPlantillaCorreo, PlantillaFinalizado>();
        services.AddSingleton<IPlantillaCorreo, PlantillaRechazada>();
        services.AddSingleton<IPlantillaCorreo, PlantillaBloqueada>();
        services.AddSingleton<IPlantillaCorreo, PlantillaFallida>();

        services.AddScoped<IMessageHandler<CargaFinalizadaMensaje>, CargaFinalizadaMessageHandler>();
        return services.AddCqrs(typeof(NotificacionesApplicationExtensions).Assembly);
    }
}
