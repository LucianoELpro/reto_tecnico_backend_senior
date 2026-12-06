using BuildingBlocks.Persistence.Dapper;
using BuildingBlocks.Persistence.Migrations;
using CargaMasiva.Infrastructure.Persistence;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TestSupport;

[assembly: AssemblyFixture(typeof(CargaMasiva.Tests.Infrastructure.CargaDb))]

namespace CargaMasiva.Tests.Infrastructure;

/// <summary>Un PostgreSQL para todas las pruebas de integración de Carga Masiva, ya migrado como carga_svc.</summary>
public sealed class CargaDb : IAsyncLifetime
{
    private static long _siguienteId = 1_000;

    private readonly PostgresReto _postgres = new();

    public string CadenaCarga => _postgres.CadenaPara("carga_svc");

    public string CadenaControl => _postgres.CadenaPara("control_svc");

    public PostgresReto Postgres => _postgres;

    public static long NuevoIdCarga() => Interlocked.Increment(ref _siguienteId);

    public async ValueTask InitializeAsync()
    {
        DapperPostgres.Configurar();
        await _postgres.IniciarAsync();
        await using var db = CrearContexto();
        await db.MigrarConCandadoAsync(CancellationToken.None);
    }

    internal CargaDbContext CrearContexto() =>
        new(((DbContextOptionsBuilder<CargaDbContext>)CargaDbContext.Configurar(
            new DbContextOptionsBuilder<CargaDbContext>(), CadenaCarga)).Options);

    public async Task<T> ConConexionAsync<T>(Func<NpgsqlConnection, Task<T>> accion)
    {
        await using var conexion = new NpgsqlConnection(CadenaCarga);
        return await accion(conexion);
    }

    /// <summary>Deja una carga lista para consolidar: filas en staging y su resumen sin consolidar.</summary>
    public Task<int> StagingAsync(long idCarga, params (int Fila, string Codigo, string Periodo)[] filas) =>
        ConConexionAsync(async c =>
        {
            foreach (var f in filas)
            {
                await c.ExecuteAsync(
                    """
                    INSERT INTO carga.staging_fila (id_carga, numero_fila, periodo, codigo_producto, nombre_producto, precio)
                    VALUES (@idCarga, @Fila, @Periodo, @Codigo, 'Producto ' || @Codigo, 10)
                    """,
                    new { idCarga, f.Fila, f.Periodo, f.Codigo });
            }

            return await c.ExecuteAsync(
                "INSERT INTO carga.resumen_carga (id_carga, leidas, validas, invalidas, vacias) VALUES (@idCarga, @n, @n, 0, 0)",
                new { idCarga, n = filas.Length });
        });

    public ValueTask DisposeAsync() => _postgres.DisposeAsync();
}
