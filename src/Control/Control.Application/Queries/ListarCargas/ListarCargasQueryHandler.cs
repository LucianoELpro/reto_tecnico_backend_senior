using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using Control.Application.Abstractions.Persistence;
using Control.Application.Common;

namespace Control.Application.Queries.ListarCargas;

/// <summary>Solo las cargas del usuario del token: nadie ve el historial de otro.</summary>
public sealed class ListarCargasQueryHandler(ILecturaCargas lectura) : IQueryHandler<ListarCargasQuery, Paginado<CargaResumenDto>>
{
    public async Task<Result<Paginado<CargaResumenDto>>> HandleAsync(ListarCargasQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        var pagina = await lectura.ListarAsync(query.Usuario, query.Pagina, query.Tamano, cancellationToken).ConfigureAwait(false);
        return Result<Paginado<CargaResumenDto>>.Success(pagina);
    }
}
