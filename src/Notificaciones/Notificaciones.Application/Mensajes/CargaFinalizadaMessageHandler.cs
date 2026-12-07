using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Abstractions.Messaging;
using Notificaciones.Application.Commands.EnviarNotificacion;
using Notificaciones.Application.Common;

namespace Notificaciones.Application.Mensajes;

public sealed class CargaFinalizadaMessageHandler(IDispatcher dispatcher) : IMessageHandler<CargaFinalizadaMensaje>
{
    public async Task HandleAsync(MessageEnvelope<CargaFinalizadaMensaje> message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        var resultado = await dispatcher
            .SendAsync(new EnviarNotificacionCommand(message.MessageId, message.Payload), cancellationToken)
            .ConfigureAwait(false);

        if (resultado.IsFailure)
        {
            throw new InvalidOperationException($"No se pudo notificar la carga {message.Payload.IdCarga}: {resultado.Error!.Message}");
        }
    }
}
