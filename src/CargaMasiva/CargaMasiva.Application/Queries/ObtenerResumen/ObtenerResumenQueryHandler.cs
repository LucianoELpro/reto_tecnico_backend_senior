using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using CargaMasiva.Application.Abstractions.Persistence;
using CargaMasiva.Application.Common;

namespace CargaMasiva.Application.Queries.ObtenerResumen;

public sealed class ObtenerResumenQueryHandler(ILecturaCarga lectura) : IQueryHandler<ObtenerResumenQuery, ResumenDto>
{
    public async Task<Result<ResumenDto>> HandleAsync(ObtenerResumenQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        var resumen = await lectura.ObtenerResumenAsync(query.IdCarga, query.Usuario, cancellationToken).ConfigureAwait(false);
        return resumen is null ? CargaErrors.CargaNoEncontrada : Result<ResumenDto>.Success(resumen);
    }
}
