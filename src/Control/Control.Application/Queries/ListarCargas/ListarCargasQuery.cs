using BuildingBlocks.Application.Abstractions.Cqrs;
using Control.Application.Common;

namespace Control.Application.Queries.ListarCargas;

public sealed record ListarCargasQuery(string Usuario, int Pagina = 1, int Tamano = 20) : IQuery<Paginado<CargaResumenDto>>;
