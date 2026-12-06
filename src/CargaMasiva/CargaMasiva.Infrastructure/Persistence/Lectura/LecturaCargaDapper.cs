using System.Text.Json;
using CargaMasiva.Application.Abstractions.Persistence;
using CargaMasiva.Application.Common;
using Dapper;
using Npgsql;

namespace CargaMasiva.Infrastructure.Persistence.Lectura;

/// <summary>
/// Consultas de solo lectura. La propiedad de la carga se comprueba con resumen_carga.usuario:
/// si la carga no es del usuario del token, se responde como si no existiera.
/// </summary>
internal sealed class LecturaCargaDapper(NpgsqlDataSource dataSource) : ILecturaCarga
{
    private const string EsDelUsuario = "EXISTS (SELECT 1 FROM carga.resumen_carga WHERE id_carga = @idCarga AND usuario = @usuario)";

    public async Task<ResumenDto?> ObtenerResumenAsync(long idCarga, string usuario, CancellationToken cancellationToken)
    {
        var conexion = await dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using (conexion.ConfigureAwait(false))
        {
            return await conexion.QuerySingleOrDefaultAsync<ResumenDto>(new CommandDefinition(
                """
                SELECT id_carga AS IdCarga, leidas AS Leidas, validas AS Validas, invalidas AS Invalidas, vacias AS Vacias,
                       insertadas AS Insertadas, existentes AS Existentes
                FROM carga.resumen_carga
                WHERE id_carga = @idCarga AND usuario = @usuario
                """,
                new { idCarga, usuario },
                cancellationToken: cancellationToken)).ConfigureAwait(false);
        }
    }

    public async Task<Paginado<RegistroDto>?> ListarRegistrosAsync(long idCarga, string usuario, int pagina, int tamano, CancellationToken cancellationToken)
    {
        var conexion = await dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using (conexion.ConfigureAwait(false))
        {
            var p = new { idCarga, usuario, limite = tamano, salto = (pagina - 1) * tamano };
            if (!await conexion.ExecuteScalarAsync<bool>(new CommandDefinition($"SELECT {EsDelUsuario}", p, cancellationToken: cancellationToken))
                .ConfigureAwait(false))
            {
                return null;
            }

            var items = await conexion.QueryAsync<RegistroDto>(new CommandDefinition(
                """
                SELECT codigo_producto AS CodigoProducto, nombre AS NombreProducto, precio AS Precio, periodo AS Periodo
                FROM carga.producto
                WHERE id_carga = @idCarga
                ORDER BY codigo_producto
                LIMIT @limite OFFSET @salto
                """,
                p, cancellationToken: cancellationToken)).ConfigureAwait(false);
            var total = await conexion.ExecuteScalarAsync<long>(new CommandDefinition(
                "SELECT count(*) FROM carga.producto WHERE id_carga = @idCarga", p, cancellationToken: cancellationToken)).ConfigureAwait(false);

            return new Paginado<RegistroDto>(items.AsList(), pagina, tamano, total);
        }
    }

    public async Task<Paginado<FallidoDto>?> ListarFallidosAsync(long idCarga, string usuario, int pagina, int tamano, CancellationToken cancellationToken)
    {
        var conexion = await dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using (conexion.ConfigureAwait(false))
        {
            var p = new { idCarga, usuario, limite = tamano, salto = (pagina - 1) * tamano };
            if (!await conexion.ExecuteScalarAsync<bool>(new CommandDefinition($"SELECT {EsDelUsuario}", p, cancellationToken: cancellationToken))
                .ConfigureAwait(false))
            {
                return null;
            }

            var filas = await conexion.QueryAsync<(int NumeroFila, string Motivo, string Datos)>(new CommandDefinition(
                """
                SELECT numero_fila, motivo, datos::text
                FROM carga.registro_fallido
                WHERE id_carga = @idCarga
                ORDER BY numero_fila
                LIMIT @limite OFFSET @salto
                """,
                p, cancellationToken: cancellationToken)).ConfigureAwait(false);
            var total = await conexion.ExecuteScalarAsync<long>(new CommandDefinition(
                "SELECT count(*) FROM carga.registro_fallido WHERE id_carga = @idCarga", p, cancellationToken: cancellationToken)).ConfigureAwait(false);

            var items = filas.Select(f =>
            {
                using var json = JsonDocument.Parse(f.Datos);
                return new FallidoDto(f.NumeroFila, f.Motivo, json.RootElement.Clone());
            }).ToList();

            return new Paginado<FallidoDto>(items, pagina, tamano, total);
        }
    }
}
