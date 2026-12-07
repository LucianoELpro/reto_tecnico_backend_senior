using BuildingBlocks.Persistence.Dapper;
using BuildingBlocks.Persistence.Migrations;
using Control.Infrastructure.Persistence;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TestSupport;

[assembly: AssemblyFixture(typeof(Control.Tests.Infrastructure.ControlDb))]

namespace Control.Tests.Infrastructure;

public sealed class ControlDb : IAsyncLifetime
{
    private readonly PostgresReto _postgres = new();

    public string CadenaControl => _postgres.CadenaPara("control_svc");

    public string CadenaCarga => _postgres.CadenaPara("carga_svc");

    public async ValueTask InitializeAsync()
    {
        DapperPostgres.Configurar();
        await _postgres.IniciarAsync();
        await using var db = CrearContexto();
        await db.MigrarConCandadoAsync(CancellationToken.None);
    }

    internal ControlDbContext CrearContexto() =>
        new(((DbContextOptionsBuilder<ControlDbContext>)ControlDbContext.Configurar(
            new DbContextOptionsBuilder<ControlDbContext>(), CadenaControl)).Options);

    public async Task<long> CrearCargaAsync(string usuario = "cargador@reto.local", string nombre = "a.xlsx")
    {
        await using var conexion = new NpgsqlConnection(CadenaControl);
        return await conexion.ExecuteScalarAsync<long>(
            """
            INSERT INTO control.carga_archivo (nombre_archivo, tamano_bytes, usuario, estado, fecha_registro)
            VALUES (@nombre, 100, @usuario, 'Pendiente', now()) RETURNING id
            """,
            new { nombre, usuario });
    }

    public ValueTask DisposeAsync() => _postgres.DisposeAsync();
}
