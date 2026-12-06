using BuildingBlocks.Application.Results;
using Control.Application.Abstractions.Trazabilidad;
using Control.Application.Common;
using Control.Domain.Cargas;
using Dapper;
using Npgsql;

namespace Control.Infrastructure.Trazabilidad;

/// <summary>Llama al procedimiento control.sp_transicionar_estado: la única forma de cambiar un estado.</summary>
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

            return resultado switch
            {
                "OK" or "SIN_CAMBIO" => Result.Success(),
                "NO_EXISTE" => Result.Failure(ControlErrors.CargaNoEncontrada),
                _ => Result.Failure(ControlErrors.TransicionInvalida),
            };
        }
    }
}
