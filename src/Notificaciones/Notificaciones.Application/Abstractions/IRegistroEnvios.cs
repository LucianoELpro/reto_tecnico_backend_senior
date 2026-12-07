using Notificaciones.Domain.Correos;

namespace Notificaciones.Application.Abstractions;

public interface IRegistroEnvios
{
    Task<bool> YaEnviadoAsync(Guid messageId, CancellationToken cancellationToken);

    Task RegistrarAsync(Guid messageId, long idCarga, Correo correo, CancellationToken cancellationToken);
}
