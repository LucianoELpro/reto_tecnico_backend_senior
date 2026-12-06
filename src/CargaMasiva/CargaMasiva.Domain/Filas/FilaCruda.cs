namespace CargaMasiva.Domain.Filas;

/// <summary>Una fila tal como viene del Excel: todo texto, sin limpiar ni validar.</summary>
public sealed record FilaCruda(int NumeroFila, string? Periodo, string? CodigoProducto, string? NombreProducto, string? Precio);
