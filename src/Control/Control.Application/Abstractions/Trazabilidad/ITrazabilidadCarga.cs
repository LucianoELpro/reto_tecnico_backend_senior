using BuildingBlocks.Application.Results;
using Control.Domain.Cargas;

namespace Control.Application.Abstractions.Trazabilidad;

/// <summary>Cambia el estado de una carga a través del procedimiento control.sp_transicionar_estado.</summary>
public interface ITrazabilidadCarga
{
    Task<Result> TransicionarAsync(long idCarga, EstadoCarga nuevo, string origen, string? detalle, CancellationToken cancellationToken);
}
