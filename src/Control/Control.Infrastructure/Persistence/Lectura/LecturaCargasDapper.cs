using Control.Application.Abstractions.Persistence;
using Control.Application.Common;
using Dapper;
using Npgsql;

namespace Control.Infrastructure.Persistence.Lectura;

/// <summary>Consultas de solo lectura con SQL directo: rápidas y con la forma exacta que necesita la pantalla.</summary>
internal sealed class LecturaCargasDapper(NpgsqlDataSource dataSource) : ILecturaCargas
{
    public async Task<Paginado<CargaResumenDto>> ListarAsync(string usuario, int pagina, int tamano, CancellationToken cancellationToken)
    {
        var conexion = await dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using (conexion.ConfigureAwait(false))
        {
            var parametros = new { usuario, limite = tamano, salto = (pagina - 1) * tamano };

            var items = await conexion.QueryAsync<CargaResumenDto>(new CommandDefinition(
                """
                SELECT id AS IdCarga, nombre_archivo AS NombreArchivo, estado AS Estado,
                       fecha_registro AS FechaRegistro, fecha_fin AS FechaFin
                FROM control.carga_archivo
                WHERE usuario = @usuario
                ORDER BY fecha_registro DESC, id DESC
                LIMIT @limite OFFSET @salto
                """,
                parametros,
                cancellationToken: cancellationToken)).ConfigureAwait(false);

            var total = await conexion.ExecuteScalarAsync<long>(new CommandDefinition(
                "SELECT count(*) FROM control.carga_archivo WHERE usuario = @usuario",
                parametros,
                cancellationToken: cancellationToken)).ConfigureAwait(false);

            return new Paginado<CargaResumenDto>(items.AsList(), pagina, tamano, total);
        }
    }

    public async Task<CargaDetalleDto?> ObtenerAsync(long idCarga, string usuario, CancellationToken cancellationToken)
    {
        var conexion = await dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using (conexion.ConfigureAwait(false))
        {
            var carga = await conexion.QuerySingleOrDefaultAsync<FilaCarga>(new CommandDefinition(
                """
                SELECT id AS IdCarga, nombre_archivo AS NombreArchivo, tamano_bytes AS TamanoBytes, estado AS Estado,
                       fecha_registro AS FechaRegistro, fecha_fin AS FechaFin
                FROM control.carga_archivo
                WHERE id = @idCarga AND usuario = @usuario
                """,
                new { idCarga, usuario },
                cancellationToken: cancellationToken)).ConfigureAwait(false);

            if (carga is null)
            {
                return null;
            }

            var historial = await conexion.QueryAsync<TransicionDto>(new CommandDefinition(
                """
                SELECT estado_anterior AS EstadoAnterior, estado_nuevo AS EstadoNuevo, origen AS Origen,
                       detalle AS Detalle, fecha AS Fecha
                FROM control.carga_estado_historial
                WHERE id_carga = @idCarga
                ORDER BY fecha, id
                """,
                new { idCarga },
                cancellationToken: cancellationToken)).ConfigureAwait(false);

            return new CargaDetalleDto(
                carga.IdCarga, carga.NombreArchivo, carga.TamanoBytes, carga.Estado, carga.FechaRegistro, carga.FechaFin, historial.AsList());
        }
    }

    private sealed record FilaCarga(
        long IdCarga, string NombreArchivo, long TamanoBytes, string Estado, DateTimeOffset FechaRegistro, DateTimeOffset? FechaFin);
}
