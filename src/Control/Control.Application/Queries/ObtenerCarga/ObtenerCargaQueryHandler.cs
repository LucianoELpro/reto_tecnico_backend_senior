using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using Control.Application.Abstractions.Persistence;
using Control.Application.Common;

namespace Control.Application.Queries.ObtenerCarga;

public sealed class ObtenerCargaQueryHandler(ILecturaCargas lectura) : IQueryHandler<ObtenerCargaQuery, CargaDetalleDto>
{
    public async Task<Result<CargaDetalleDto>> HandleAsync(ObtenerCargaQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        var detalle = await lectura.ObtenerAsync(query.IdCarga, query.Usuario, cancellationToken).ConfigureAwait(false);
        return detalle is null ? ControlErrors.CargaNoEncontrada : Result<CargaDetalleDto>.Success(detalle);
    }
}
