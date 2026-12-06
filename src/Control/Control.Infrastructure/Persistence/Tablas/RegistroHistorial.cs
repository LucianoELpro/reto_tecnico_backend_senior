namespace Control.Infrastructure.Persistence.Tablas;

/// <summary>
/// Fila de control.carga_estado_historial. Solo existe para que EF cree la tabla:
/// la escribe el procedimiento de transición y la leen las consultas (Dapper).
/// </summary>
internal sealed class RegistroHistorial
{
    public long Id { get; set; }

    public long IdCarga { get; set; }

    public string EstadoAnterior { get; set; } = string.Empty;

    public string EstadoNuevo { get; set; } = string.Empty;

    public string Origen { get; set; } = string.Empty;

    public string? Detalle { get; set; }

    public DateTimeOffset Fecha { get; set; }
}
