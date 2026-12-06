using System.ComponentModel.DataAnnotations;

namespace Notificaciones.Infrastructure.Smtp;

/// <summary>Sección "Smtp". En local apunta a Mailpit (sin usuario ni TLS); en producción, a un SMTP real.</summary>
internal sealed class SmtpOptions
{
    public const string Seccion = "Smtp";

    [Required]
    public string Host { get; init; } = "localhost";

    [Range(1, 65535)]
    public int Puerto { get; init; } = 1025;

    public string? Usuario { get; init; }

    public string? Password { get; init; }

    public bool UsarTls { get; init; }

    [Required]
    [EmailAddress]
    public string Remitente { get; init; } = "no-responder@reto.local";
}
