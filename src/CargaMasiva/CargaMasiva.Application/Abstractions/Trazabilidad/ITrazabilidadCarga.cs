using BuildingBlocks.Application.Results;
using CargaMasiva.Domain.Cargas;

namespace CargaMasiva.Application.Abstractions.Trazabilidad;

/// <summary>Cambia el estado en Control a través de control.sp_transicionar_estado (el único permiso que tiene carga_svc).</summary>
public interface ITrazabilidadCarga
{
    Task<Result> TransicionarAsync(long idCarga, EstadoCarga nuevo, string origen, string? detalle, CancellationToken cancellationToken);
}
