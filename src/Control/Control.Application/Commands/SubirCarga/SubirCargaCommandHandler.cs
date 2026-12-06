using BuildingBlocks.Application.Abstractions.Correlation;
using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Results;
using Control.Application.Abstractions.Persistence;
using Control.Application.Abstractions.Storage;
using Control.Application.Abstractions.Trazabilidad;
using Control.Application.Common;
using Control.Domain.Cargas;

namespace Control.Application.Commands.SubirCarga;

/// <summary>
/// 1) Registra la carga en Pendiente (para tener su Id).
/// 2) Sube el archivo a /cargas/{id}/{nombre}. Si el almacenamiento no responde: Fallida y 503.
/// 3) En UNA transacción: guarda la ruta y deja carga.registrada en el outbox.
/// </summary>
public sealed class SubirCargaCommandHandler(
    ICargaRepository cargas,
    IUnitOfWork unitOfWork,
    IAlmacenamientoArchivos almacenamiento,
    ITrazabilidadCarga trazabilidad,
    IOutbox outbox,
    ICorrelationContext correlation,
    TimeProvider timeProvider) : ICommandHandler<SubirCargaCommand, CargaCreadaDto>
{
    public async Task<Result<CargaCreadaDto>> HandleAsync(SubirCargaCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var ahora = timeProvider.GetUtcNow();

        var carga = CargaArchivo.Crear(command.NombreArchivo, command.TamanoBytes, command.Usuario, ahora);
        cargas.Agregar(carga);
        await unitOfWork.GuardarAsync(cancellationToken).ConfigureAwait(false);

        string ubicacion;
        try
        {
            command.Contenido.Position = 0;
            ubicacion = await almacenamiento
                .SubirAsync($"/cargas/{carga.Id}/{carga.NombreArchivo}", command.Contenido, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (AlmacenamientoNoDisponibleException)
        {
            await trazabilidad.TransicionarAsync(
                carga.Id, EstadoCarga.Fallida, OrigenesCarga.Control, "No se pudo guardar el archivo en el almacenamiento.", CancellationToken.None)
                .ConfigureAwait(false);
            return ControlErrors.AlmacenamientoNoDisponible;
        }

        carga.AsignarRuta(ubicacion);
        outbox.Agregar(CargaRegistradaMensaje.RoutingKey, new MessageEnvelope<CargaRegistradaMensaje>(
            Guid.CreateVersion7(),
            correlation.CorrelationId,
            CargaRegistradaMensaje.RoutingKey,
            ahora,
            new CargaRegistradaMensaje(carga.Id, ubicacion, carga.Usuario)));
        await unitOfWork.GuardarAsync(cancellationToken).ConfigureAwait(false);

        return Result<CargaCreadaDto>.Success(new CargaCreadaDto(carga.Id));
    }
}
