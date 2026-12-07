namespace Control.Infrastructure.Persistence.Tablas;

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
