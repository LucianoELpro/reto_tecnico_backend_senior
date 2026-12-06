using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using CargaMasiva.Application.Abstractions.Persistence;
using CargaMasiva.Application.Common;

namespace CargaMasiva.Application.Queries.ListarRegistros;

public sealed class ListarRegistrosQueryHandler(ILecturaCarga lectura) : IQueryHandler<ListarRegistrosQuery, Paginado<RegistroDto>>
{
    public async Task<Result<Paginado<RegistroDto>>> HandleAsync(ListarRegistrosQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        var pagina = await lectura.ListarRegistrosAsync(query.IdCarga, query.Usuario, query.Pagina, query.Tamano, cancellationToken)
            .ConfigureAwait(false);
        return pagina is null ? CargaErrors.CargaNoEncontrada : Result<Paginado<RegistroDto>>.Success(pagina);
    }
}
