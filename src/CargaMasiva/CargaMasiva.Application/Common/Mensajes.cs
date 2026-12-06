namespace CargaMasiva.Application.Common;

/// <summary>Lo que llega de Control: { idCarga, rutaArchivo, usuario }.</summary>
public sealed record CargaRegistradaMensaje(long IdCarga, string RutaArchivo, string Usuario);

/// <summary>Lo que se envía a Notificaciones: { idCarga, usuario, fechaFin, resultado, detalle }.</summary>
public sealed record CargaFinalizadaMensaje(long IdCarga, string Usuario, DateTimeOffset FechaFin, string Resultado, string? Detalle)
{
    public const string RoutingKey = "carga.finalizada";
}
