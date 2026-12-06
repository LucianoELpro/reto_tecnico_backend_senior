namespace Control.Application.Common;

public sealed record CargaResumenDto(
    long IdCarga,
    string NombreArchivo,
    string Estado,
    DateTimeOffset FechaRegistro,
    DateTimeOffset? FechaFin);

public sealed record CargaDetalleDto(
    long IdCarga,
    string NombreArchivo,
    long TamanoBytes,
    string Estado,
    DateTimeOffset FechaRegistro,
    DateTimeOffset? FechaFin,
    IReadOnlyList<TransicionDto> Historial);

public sealed record TransicionDto(
    string EstadoAnterior,
    string EstadoNuevo,
    string Origen,
    string? Detalle,
    DateTimeOffset Fecha);

public sealed record CargaCreadaDto(long IdCarga);
