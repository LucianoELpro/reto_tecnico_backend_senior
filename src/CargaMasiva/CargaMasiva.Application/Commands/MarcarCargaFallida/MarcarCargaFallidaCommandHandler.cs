using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Results;
using CargaMasiva.Application.Abstractions.Persistence;
using CargaMasiva.Application.Abstractions.Trazabilidad;
using CargaMasiva.Application.Common;
using CargaMasiva.Domain.Cargas;

namespace CargaMasiva.Application.Commands.MarcarCargaFallida;

public sealed class MarcarCargaFallidaCommandHandler(
    ITrazabilidadCarga trazabilidad,
    IReservaPeriodos reserva,
    IPublicadorFinalizacion finalizacion,
    TimeProvider timeProvider) : ICommandHandler<MarcarCargaFallidaCommand, bool>
{
    public async Task<Result<bool>> HandleAsync(MarcarCargaFallidaCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        await reserva.LiberarAsync(command.IdCarga, cancellationToken).ConfigureAwait(false);
        var transicion = await trazabilidad
            .TransicionarAsync(command.IdCarga, EstadoCarga.Fallida, OrigenesCarga.CargaMasiva, command.Motivo, cancellationToken)
            .ConfigureAwait(false);

        // Si ya estaba en un estado final (p. ej. Finalizado), no se fuerza nada ni se avisa de nuevo.
        if (transicion.IsFailure)
        {
            return Result<bool>.Success(false);
        }

        var ahora = timeProvider.GetUtcNow();
        await finalizacion.PublicarAsync(
            new MessageEnvelope<CargaFinalizadaMensaje>(
                IdMensaje.Para(CargaFinalizadaMensaje.RoutingKey, command.IdCarga),
                command.CorrelationId,
                CargaFinalizadaMensaje.RoutingKey,
                ahora,
                new CargaFinalizadaMensaje(command.IdCarga, command.Usuario, ahora, nameof(ResultadoProceso.Fallida), command.Motivo)),
            cancellationToken).ConfigureAwait(false);

        return Result<bool>.Success(true);
    }
}
