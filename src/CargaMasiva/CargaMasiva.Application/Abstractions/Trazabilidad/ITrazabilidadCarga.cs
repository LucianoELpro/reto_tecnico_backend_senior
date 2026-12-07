using BuildingBlocks.Application.Results;
using CargaMasiva.Domain.Cargas;

namespace CargaMasiva.Application.Abstractions.Trazabilidad;

public interface ITrazabilidadCarga
{
    Task<Result> TransicionarAsync(long idCarga, EstadoCarga nuevo, string origen, string? detalle, CancellationToken cancellationToken);
}
