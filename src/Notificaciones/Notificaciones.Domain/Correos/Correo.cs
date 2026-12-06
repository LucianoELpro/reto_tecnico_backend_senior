namespace Notificaciones.Domain.Correos;

/// <summary>Un correo listo para enviar. No sabe de SMTP: eso es infraestructura.</summary>
public sealed record Correo(string Para, string Asunto, string CuerpoHtml)
{
    public static Correo Crear(string para, string asunto, string cuerpoHtml)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(para);
        ArgumentException.ThrowIfNullOrWhiteSpace(asunto);
        ArgumentException.ThrowIfNullOrWhiteSpace(cuerpoHtml);
        return new Correo(para.Trim(), asunto.Trim(), cuerpoHtml);
    }
}
