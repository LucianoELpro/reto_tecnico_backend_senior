using System.Text.Json;

namespace CargaMasiva.Application.Common;

public sealed record Paginado<T>(IReadOnlyList<T> Items, int Pagina, int Tamano, long Total);

/// <summary>Un producto insertado por la carga.</summary>
public sealed record RegistroDto(string CodigoProducto, string NombreProducto, decimal Precio, string Periodo);

/// <summary>Una fila que no entró: número de fila del Excel, motivo y los datos crudos tal como venían.</summary>
public sealed record FallidoDto(int NumeroFila, string Motivo, JsonElement Datos);

/// <summary>Totales de la carga. Insertadas y Existentes son nulos mientras no se consolida.</summary>
public sealed record ResumenDto(long IdCarga, int Leidas, int Validas, int Invalidas, int Vacias, int? Insertadas, int? Existentes);
