using CargaMasiva.Application.Abstractions.Persistence;
using Dapper;
using Npgsql;

namespace CargaMasiva.Infrastructure.Persistence.Adaptadores;

internal sealed class ConsolidadorDapper(NpgsqlDataSource dataSource) : IConsolidador
{
    public async Task<ResultadoConsolidacion> ConsolidarAsync(long idCarga, CancellationToken cancellationToken)
    {
        var conexion = await dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using (conexion.ConfigureAwait(false))
        {
            var (insertadas, existentes) = await conexion.QuerySingleAsync<(int, int)>(new CommandDefinition(
                "CALL carga.sp_consolidar_carga(@idCarga, NULL, NULL)",
                new { idCarga },
                cancellationToken: cancellationToken)).ConfigureAwait(false);
            return new ResultadoConsolidacion(insertadas, existentes);
        }
    }
}
