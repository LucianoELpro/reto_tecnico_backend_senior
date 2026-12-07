using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Abstractions.Messaging;
using CargaMasiva.Application.Commands.MarcarCargaFallida;
using CargaMasiva.Application.Commands.ProcesarCarga;
using CargaMasiva.Application.Common;

namespace CargaMasiva.Application.Mensajes;

public sealed class CargaRegistradaMessageHandler(IDispatcher dispatcher)
    : IMessageHandler<CargaRegistradaMensaje>, IMessageExhaustedHandler<CargaRegistradaMensaje>
{
    public async Task HandleAsync(MessageEnvelope<CargaRegistradaMensaje> message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        var p = message.Payload;

        var resultado = await dispatcher
            .SendAsync(new ProcesarCargaCommand(p.IdCarga, p.RutaArchivo, p.Usuario, message.CorrelationId), cancellationToken)
            .ConfigureAwait(false);

        if (resultado.IsFailure)
        {
            throw new InvalidOperationException($"No se pudo procesar la carga {p.IdCarga}: {resultado.Error!.Message}");
        }
    }

    public async Task HandleExhaustedAsync(MessageEnvelope<CargaRegistradaMensaje> message, Exception error, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(error);

        await dispatcher.SendAsync(
            new MarcarCargaFallidaCommand(
                message.Payload.IdCarga,
                message.Payload.Usuario,
                "No se pudo procesar tras varios intentos. El equipo técnico revisará el mensaje en la DLQ.",
                message.CorrelationId),
            cancellationToken).ConfigureAwait(false);
    }
}
