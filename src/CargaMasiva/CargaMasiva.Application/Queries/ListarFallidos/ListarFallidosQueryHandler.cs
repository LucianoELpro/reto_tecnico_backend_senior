using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using CargaMasiva.Application.Abstractions.Persistence;
using CargaMasiva.Application.Common;

namespace CargaMasiva.Application.Queries.ListarFallidos;

public sealed class ListarFallidosQueryHandler(ILecturaCarga lectura) : IQueryHandler<ListarFallidosQuery, Paginado<FallidoDto>>
{
    public async Task<Result<Paginado<FallidoDto>>> HandleAsync(ListarFallidosQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        var pagina = await lectura.ListarFallidosAsync(query.IdCarga, query.Usuario, query.Pagina, query.Tamano, cancellationToken)
            .ConfigureAwait(false);
        return pagina is null ? CargaErrors.CargaNoEncontrada : Result<Paginado<FallidoDto>>.Success(pagina);
    }
}
