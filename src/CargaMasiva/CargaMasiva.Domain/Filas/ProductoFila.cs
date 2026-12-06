namespace CargaMasiva.Domain.Filas;

/// <summary>Una fila ya limpia y válida, lista para guardarse.</summary>
public sealed record ProductoFila(int NumeroFila, Periodo Periodo, string CodigoProducto, string NombreProducto, decimal Precio);
