using System.Text.Json;
using BuildingBlocks.Application.Messaging;
using CargaMasiva.Application.Abstractions.Persistence;
using CargaMasiva.Domain.Filas;
using Dapper;
using Npgsql;
using NpgsqlTypes;

namespace CargaMasiva.Infrastructure.Persistence.Adaptadores;

/// <summary>
/// Guarda el staging con COPY binario: la forma más rápida de meter muchas filas en PostgreSQL
/// (un solo viaje a la base, sin un INSERT por fila). Todo en una transacción: o queda completo o no queda nada.
/// </summary>
internal sealed class StagingFilasNpgsql(NpgsqlDataSource dataSource) : IStagingFilas
{
    public Task GuardarAsync(
        long idCarga, string usuario, IReadOnlyList<ProductoFila> validas, IReadOnlyList<ResultadoFila.Invalida> invalidas, int vacias, CancellationToken cancellationToken) =>
        EscribirAsync(idCarga, usuario, validas, validas.Count, invalidas, vacias, consolidada: false, cancellationToken);

    public Task GuardarAuditoriaAsync(
        long idCarga, string usuario, int validas, IReadOnlyList<ResultadoFila.Invalida> invalidas, int vacias, CancellationToken cancellationToken) =>
        // Sin filas en staging y con totales 0/0: la carga queda "consolidada" sin insertar nada.
        EscribirAsync(idCarga, usuario, [], validas, invalidas, vacias, consolidada: true, cancellationToken);

    private async Task EscribirAsync(
        long idCarga,
        string usuario,
        IReadOnlyList<ProductoFila> staging,
        int validas,
        IReadOnlyList<ResultadoFila.Invalida> invalidas,
        int vacias,
        bool consolidada,
        CancellationToken cancellationToken)
    {
        var conexion = await dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using (conexion.ConfigureAwait(false))
        {
            var transaccion = await conexion.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            await using (transaccion.ConfigureAwait(false))
            {
                // Idempotente: si ya se consolidó en un intento anterior, no se toca nada.
                var yaConsolidada = await conexion.ExecuteScalarAsync<bool>(new CommandDefinition(
                    "SELECT EXISTS (SELECT 1 FROM carga.resumen_carga WHERE id_carga = @idCarga AND insertadas IS NOT NULL)",
                    new { idCarga }, transaccion, cancellationToken: cancellationToken)).ConfigureAwait(false);
                if (yaConsolidada)
                {
                    return;
                }

                // Un intento anterior pudo dejar el staging a medias: se limpia y se escribe de nuevo.
                await conexion.ExecuteAsync(new CommandDefinition(
                    """
                    DELETE FROM carga.staging_fila WHERE id_carga = @idCarga;
                    DELETE FROM carga.registro_fallido WHERE id_carga = @idCarga;
                    DELETE FROM carga.resumen_carga WHERE id_carga = @idCarga;
                    """,
                    new { idCarga }, transaccion, cancellationToken: cancellationToken)).ConfigureAwait(false);

                await CopiarStagingAsync(conexion, idCarga, staging, cancellationToken).ConfigureAwait(false);
                await CopiarInvalidasAsync(conexion, idCarga, invalidas, cancellationToken).ConfigureAwait(false);

                await conexion.ExecuteAsync(new CommandDefinition(
                    """
                    INSERT INTO carga.resumen_carga (id_carga, usuario, leidas, validas, invalidas, vacias, insertadas, existentes)
                    VALUES (@idCarga, @usuario, @leidas, @validas, @invalidas, @vacias, @insertadas, @existentes)
                    """,
                    new
                    {
                        idCarga,
                        usuario,
                        leidas = validas + invalidas.Count + vacias,
                        validas,
                        invalidas = invalidas.Count,
                        vacias,
                        insertadas = consolidada ? 0 : (int?)null,
                        existentes = consolidada ? 0 : (int?)null,
                    },
                    transaccion, cancellationToken: cancellationToken)).ConfigureAwait(false);

                await transaccion.CommitAsync(cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private static async Task CopiarStagingAsync(NpgsqlConnection conexion, long idCarga, IReadOnlyList<ProductoFila> filas, CancellationToken ct)
    {
        var copia = await conexion.BeginBinaryImportAsync(
            "COPY carga.staging_fila (id_carga, numero_fila, periodo, codigo_producto, nombre_producto, precio) FROM STDIN (FORMAT BINARY)", ct)
            .ConfigureAwait(false);
        await using (copia.ConfigureAwait(false))
        {
            foreach (var f in filas)
            {
                await copia.StartRowAsync(ct).ConfigureAwait(false);
                await copia.WriteAsync(idCarga, NpgsqlDbType.Bigint, ct).ConfigureAwait(false);
                await copia.WriteAsync(f.NumeroFila, NpgsqlDbType.Integer, ct).ConfigureAwait(false);
                await copia.WriteAsync(f.Periodo.Valor, NpgsqlDbType.Varchar, ct).ConfigureAwait(false);
                await copia.WriteAsync(f.CodigoProducto, NpgsqlDbType.Varchar, ct).ConfigureAwait(false);
                await copia.WriteAsync(f.NombreProducto, NpgsqlDbType.Varchar, ct).ConfigureAwait(false);
                await copia.WriteAsync(f.Precio, NpgsqlDbType.Numeric, ct).ConfigureAwait(false);
            }

            await copia.CompleteAsync(ct).ConfigureAwait(false);
        }
    }

    private static async Task CopiarInvalidasAsync(
        NpgsqlConnection conexion, long idCarga, IReadOnlyList<ResultadoFila.Invalida> invalidas, CancellationToken ct)
    {
        var copia = await conexion.BeginBinaryImportAsync(
            "COPY carga.registro_fallido (id_carga, numero_fila, motivo, datos) FROM STDIN (FORMAT BINARY)", ct).ConfigureAwait(false);
        await using (copia.ConfigureAwait(false))
        {
            foreach (var i in invalidas)
            {
                var datos = JsonSerializer.Serialize(
                    new { i.Cruda.Periodo, i.Cruda.CodigoProducto, i.Cruda.NombreProducto, i.Cruda.Precio }, MessageJson.Options);
                await copia.StartRowAsync(ct).ConfigureAwait(false);
                await copia.WriteAsync(idCarga, NpgsqlDbType.Bigint, ct).ConfigureAwait(false);
                await copia.WriteAsync(i.NumeroFila, NpgsqlDbType.Integer, ct).ConfigureAwait(false);
                await copia.WriteAsync(i.Motivo.Length > 500 ? i.Motivo[..500] : i.Motivo, NpgsqlDbType.Varchar, ct).ConfigureAwait(false);
                await copia.WriteAsync(datos, NpgsqlDbType.Jsonb, ct).ConfigureAwait(false);
            }

            await copia.CompleteAsync(ct).ConfigureAwait(false);
        }
    }
}
