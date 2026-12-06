using Notificaciones.Domain.Correos;

namespace Notificaciones.Application.Abstractions;

/// <summary>"Necesito enviar un correo". La implementación (MailKit + SMTP) vive en infraestructura.</summary>
public interface IEnviadorCorreo
{
    Task EnviarAsync(Correo correo, CancellationToken cancellationToken);
}
