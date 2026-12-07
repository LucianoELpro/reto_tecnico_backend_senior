using BuildingBlocks.Application.Results;
using Notificaciones.Domain.Cargas;

namespace Notificaciones.Application.Abstractions;

public interface ITrazabilidadCarga
{
    Task<Result> TransicionarAsync(long idCarga, EstadoCarga nuevo, string origen, string? detalle, CancellationToken cancellationToken);
}
