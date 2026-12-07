using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using Notificaciones.Application.Abstractions;
using Notificaciones.Application.Common;
using Notificaciones.Application.Plantillas;
using Notificaciones.Domain.Cargas;

namespace Notificaciones.Application.Commands.EnviarNotificacion;

public sealed class EnviarNotificacionCommandHandler(
    IEnumerable<IPlantillaCorreo> plantillas,
    IEnviadorCorreo enviador,
    IRegistroEnvios registro,
    ITrazabilidadCarga trazabilidad) : ICommandHandler<EnviarNotificacionCommand, bool>
{
    public async Task<Result<bool>> HandleAsync(EnviarNotificacionCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var mensaje = command.Mensaje;

        var plantilla = plantillas.SingleOrDefault(p => p.Aplica(mensaje.Resultado));
        if (plantilla is null)
        {
            return Error.Validation("notificaciones.resultado_desconocido", $"No hay plantilla para el resultado '{mensaje.Resultado}'.");
        }

        var enviado = false;
        if (!await registro.YaEnviadoAsync(command.MessageId, cancellationToken).ConfigureAwait(false))
        {
            var correo = plantilla.Construir(mensaje);
            await enviador.EnviarAsync(correo, cancellationToken).ConfigureAwait(false);
            await registro.RegistrarAsync(command.MessageId, mensaje.IdCarga, correo, cancellationToken).ConfigureAwait(false);
            enviado = true;
        }

        if (string.Equals(mensaje.Resultado, nameof(EstadoCarga.Finalizado), StringComparison.OrdinalIgnoreCase))
        {
            var transicion = await trazabilidad.TransicionarAsync(
                mensaje.IdCarga, EstadoCarga.Notificado, OrigenesCarga.Notificaciones, $"Correo enviado a {mensaje.Usuario}", cancellationToken)
                .ConfigureAwait(false);
            if (transicion.IsFailure)
            {
                return transicion.Error!;
            }
        }

        return Result<bool>.Success(enviado);
    }
}
