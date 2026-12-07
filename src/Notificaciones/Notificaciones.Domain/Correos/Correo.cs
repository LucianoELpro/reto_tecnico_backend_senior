namespace Notificaciones.Domain.Correos;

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
