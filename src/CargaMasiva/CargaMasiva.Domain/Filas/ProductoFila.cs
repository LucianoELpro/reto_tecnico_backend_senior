namespace CargaMasiva.Domain.Filas;

public sealed record ProductoFila(int NumeroFila, Periodo Periodo, string CodigoProducto, string NombreProducto, decimal Precio);
