using System.Text.Json;

namespace CargaMasiva.Application.Common;

public sealed record Paginado<T>(IReadOnlyList<T> Items, int Pagina, int Tamano, long Total);

public sealed record RegistroDto(string CodigoProducto, string NombreProducto, decimal Precio, string Periodo);

public sealed record FallidoDto(int NumeroFila, string Motivo, JsonElement Datos);

public sealed record ResumenDto(long IdCarga, int Leidas, int Validas, int Invalidas, int Vacias, int? Insertadas, int? Existentes);
