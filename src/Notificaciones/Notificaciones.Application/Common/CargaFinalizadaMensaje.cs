namespace Notificaciones.Application.Common;

public sealed record CargaFinalizadaMensaje(long IdCarga, string Usuario, DateTimeOffset FechaFin, string Resultado, string? Detalle);
