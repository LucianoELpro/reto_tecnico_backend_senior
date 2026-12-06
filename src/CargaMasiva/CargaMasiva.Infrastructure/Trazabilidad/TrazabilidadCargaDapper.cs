using BuildingBlocks.Application.Results;
using CargaMasiva.Application.Abstractions.Trazabilidad;
using CargaMasiva.Application.Common;
using CargaMasiva.Domain.Cargas;
using Dapper;
using Npgsql;

namespace CargaMasiva.Infrastructure.Trazabilidad;

/// <summary>
/// Carga Masiva no puede tocar las tablas de Control (carga_svc no tiene permiso):
/// solo puede ejecutar el procedimiento control.sp_transicionar_estado.
/// </summary>
internal sealed class TrazabilidadCargaDapper(NpgsqlDataSource dataSource) : ITrazabilidadCarga
{
    public async Task<Result> TransicionarAsync(long idCarga, EstadoCarga nuevo, string origen, string? detalle, CancellationToken cancellationToken)
    {
        var conexion = await dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using (conexion.ConfigureAwait(false))
        {
            var resultado = await conexion.QuerySingleAsync<string>(new CommandDefinition(
                "CALL control.sp_transicionar_estado(@idCarga, @estado, @origen, @detalle, NULL)",
                new { idCarga, estado = nuevo.ToString(), origen, detalle = Recortar(detalle) },
                cancellationToken: cancellationToken)).ConfigureAwait(false);

            return resultado switch
            {
                "OK" or "SIN_CAMBIO" => Result.Success(),
                "NO_EXISTE" => Result.Failure(CargaErrors.CargaNoEncontrada),
                _ => Result.Failure(CargaErrors.TransicionInvalida),
            };
        }
    }

    private static string? Recortar(string? detalle) => detalle is { Length: > 2000 } ? detalle[..2000] : detalle;
}
