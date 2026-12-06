using BuildingBlocks.Persistence.Dapper;
using BuildingBlocks.Persistence.Migrations;
using CargaMasiva.Infrastructure.Persistence;
using Control.Infrastructure.DependencyInjection;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using TestSupport;

[assembly: AssemblyFixture(typeof(CargaMasiva.Tests.Infrastructure.CargaDb))]

namespace CargaMasiva.Tests.Infrastructure;

/// <summary>
/// Un PostgreSQL para todas las pruebas de integración de Carga Masiva, con los esquemas "control" y "carga"
/// migrados (cada uno con su usuario), igual que en docker-compose.
/// </summary>
public sealed class CargaDb : IAsyncLifetime
{
    private static long _siguienteId = 1_000;

    private readonly PostgresReto _postgres = new();

    public string CadenaCarga => _postgres.CadenaPara("carga_svc");

    public string CadenaControl => _postgres.CadenaPara("control_svc");

    public static long NuevoIdCarga() => Interlocked.Increment(ref _siguienteId);

    public async ValueTask InitializeAsync()
    {
        DapperPostgres.Configurar();
        await _postgres.IniciarAsync();
        await MigrarControlAsync();
        await using var db = CrearContexto();
        await db.MigrarConCandadoAsync(CancellationToken.None);
    }

    // El procedimiento de transición vive en el esquema de Control: se migra con su propio registro DI.
    private async Task MigrarControlAsync()
    {
        var configuracion = new ConfigurationBuilder().AddInMemoryCollection(
        [
            new("ConnectionStrings:Control", CadenaControl),
        ]).Build();
        var services = new ServiceCollection().AddLogging();
        services.AddControlInfrastructure(configuracion);
        await using var sp = services.BuildServiceProvider();
        await ControlInfrastructureExtensions.InicializarBaseDeDatosAsync(sp, CancellationToken.None);
    }

    internal CargaDbContext CrearContexto() =>
        new(((DbContextOptionsBuilder<CargaDbContext>)CargaDbContext.Configurar(
            new DbContextOptionsBuilder<CargaDbContext>(), CadenaCarga)).Options);

    public async Task<T> ConConexionAsync<T>(Func<NpgsqlConnection, Task<T>> accion, string? cadena = null)
    {
        await using var conexion = new NpgsqlConnection(cadena ?? CadenaCarga);
        return await accion(conexion);
    }

    /// <summary>Registra una carga en Control (estado Pendiente), como lo haría la subida.</summary>
    public Task<long> CrearCargaEnControlAsync(string usuario = "ana@reto.local") =>
        ConConexionAsync(
            c => c.ExecuteScalarAsync<long>(
                """
                INSERT INTO control.carga_archivo (nombre_archivo, tamano_bytes, usuario, estado, ruta_archivo, fecha_registro)
                VALUES ('productos.xlsx', 100, @usuario, 'Pendiente', 'seaweed://cargas/x/productos.xlsx', now()) RETURNING id
                """,
                new { usuario }),
            CadenaControl);

    public Task<string> EstadoEnControlAsync(long idCarga) =>
        ConConexionAsync(c => c.QuerySingleAsync<string>("SELECT estado FROM control.carga_archivo WHERE id = @idCarga", new { idCarga }), CadenaControl);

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
