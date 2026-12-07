namespace CargaMasiva.Application.Common;

public sealed record CargaRegistradaMensaje(long IdCarga, string RutaArchivo, string Usuario);

public sealed record CargaFinalizadaMensaje(long IdCarga, string Usuario, DateTimeOffset FechaFin, string Resultado, string? Detalle)
{
    public const string RoutingKey = "carga.finalizada";
}
