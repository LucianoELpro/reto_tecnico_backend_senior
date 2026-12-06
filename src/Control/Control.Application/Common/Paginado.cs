namespace Control.Application.Common;

public sealed record Paginado<T>(IReadOnlyList<T> Items, int Pagina, int Tamano, long Total);
