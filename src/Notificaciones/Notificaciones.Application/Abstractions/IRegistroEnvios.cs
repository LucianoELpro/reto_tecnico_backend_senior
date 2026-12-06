using Notificaciones.Domain.Correos;

namespace Notificaciones.Application.Abstractions;

/// <summary>
/// Qué correos ya se enviaron (tabla notificacion.notificacion_enviada).
/// Si el mismo mensaje llega dos veces, el segundo no vuelve a enviar el correo.
/// </summary>
public interface IRegistroEnvios
{
    Task<bool> YaEnviadoAsync(Guid messageId, CancellationToken cancellationToken);

    Task RegistrarAsync(Guid messageId, long idCarga, Correo correo, CancellationToken cancellationToken);
}
