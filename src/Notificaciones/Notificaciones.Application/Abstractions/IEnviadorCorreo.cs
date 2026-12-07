using Notificaciones.Domain.Correos;

namespace Notificaciones.Application.Abstractions;

public interface IEnviadorCorreo
{
    Task EnviarAsync(Correo correo, CancellationToken cancellationToken);
}
