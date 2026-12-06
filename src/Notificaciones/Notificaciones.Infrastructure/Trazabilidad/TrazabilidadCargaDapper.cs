using BuildingBlocks.Application.Results;
using Dapper;
using Notificaciones.Application.Abstractions;
using Notificaciones.Domain.Cargas;
using Npgsql;

namespace Notificaciones.Infrastructure.Trazabilidad;

/// <summary>notificacion_svc solo puede ejecutar control.sp_transicionar_estado: nunca toca las tablas de Control.</summary>
internal sealed class TrazabilidadCargaDapper(NpgsqlDataSource dataSource) : ITrazabilidadCarga
{
    public async Task<Result> TransicionarAsync(long idCarga, EstadoCarga nuevo, string origen, string? detalle, CancellationToken cancellationToken)
    {
        var conexion = await dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using (conexion.ConfigureAwait(false))
        {
            var resultado = await conexion.QuerySingleAsync<string>(new CommandDefinition(
                "CALL control.sp_transicionar_estado(@idCarga, @estado, @origen, @detalle, NULL)",
                new { idCarga, estado = nuevo.ToString(), origen, detalle },
                cancellationToken: cancellationToken)).ConfigureAwait(false);

            return resultado is "OK" or "SIN_CAMBIO"
                ? Result.Success()
                : Result.Failure(Error.Conflict("notificaciones.transicion", $"Control respondió {resultado} al pasar la carga {idCarga} a {nuevo}."));
        }
    }
}
