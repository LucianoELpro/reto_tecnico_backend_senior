namespace Notificaciones.Application.Common;

/// <summary>
/// Lo que llega de Carga Masiva: { idCarga, usuario, fechaFin, resultado, detalle }.
/// Copia propia del contrato: los servicios comparten el formato JSON, no el código.
/// </summary>
public sealed record CargaFinalizadaMensaje(long IdCarga, string Usuario, DateTimeOffset FechaFin, string Resultado, string? Detalle);
