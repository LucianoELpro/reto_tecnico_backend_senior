namespace Control.Application.Common;

/// <summary>
/// Contrato del mensaje que recibe Carga Masiva: { idCarga, rutaArchivo, usuario }.
/// Cada servicio tiene su propia copia: comparten el formato JSON, no el código.
/// </summary>
public sealed record CargaRegistradaMensaje(long IdCarga, string RutaArchivo, string Usuario)
{
    public const string RoutingKey = "carga.registrada";
}
