namespace Notificaciones.Infrastructure.Persistence.Tablas;

internal sealed class NotificacionEnviada
{
    public Guid MessageId { get; set; }

    public long IdCarga { get; set; }

    public string Para { get; set; } = string.Empty;

    public string Asunto { get; set; } = string.Empty;

    public DateTimeOffset EnviadoEn { get; set; }
}
