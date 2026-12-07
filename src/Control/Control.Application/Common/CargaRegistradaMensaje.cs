namespace Control.Application.Common;

public sealed record CargaRegistradaMensaje(long IdCarga, string RutaArchivo, string Usuario)
{
    public const string RoutingKey = "carga.registrada";
}
