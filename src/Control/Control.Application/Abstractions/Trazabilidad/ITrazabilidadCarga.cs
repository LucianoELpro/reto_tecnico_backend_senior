using BuildingBlocks.Application.Results;
using Control.Domain.Cargas;

namespace Control.Application.Abstractions.Trazabilidad;

public interface ITrazabilidadCarga
{
    Task<Result> TransicionarAsync(long idCarga, EstadoCarga nuevo, string origen, string? detalle, CancellationToken cancellationToken);
}
