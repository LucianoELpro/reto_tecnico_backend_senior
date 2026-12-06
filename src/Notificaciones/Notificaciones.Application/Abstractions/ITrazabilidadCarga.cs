using BuildingBlocks.Application.Results;
using Notificaciones.Domain.Cargas;

namespace Notificaciones.Application.Abstractions;

/// <summary>Cambia el estado en Control con control.sp_transicionar_estado (notificacion_svc no puede tocar sus tablas).</summary>
public interface ITrazabilidadCarga
{
    Task<Result> TransicionarAsync(long idCarga, EstadoCarga nuevo, string origen, string? detalle, CancellationToken cancellationToken);
}
