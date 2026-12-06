using BuildingBlocks.Application.Abstractions.Cqrs;
using CargaMasiva.Application.Common;

namespace CargaMasiva.Application.Queries.ListarFallidos;

public sealed record ListarFallidosQuery(long IdCarga, string Usuario, int Pagina = 1, int Tamano = 20) : IQuery<Paginado<FallidoDto>>;
