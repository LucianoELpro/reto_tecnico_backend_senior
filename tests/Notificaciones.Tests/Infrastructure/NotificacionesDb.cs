using BuildingBlocks.Persistence.Migrations;
using Control.Infrastructure.DependencyInjection;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notificaciones.Infrastructure.Persistence;
using Npgsql;
using TestSupport;

[assembly: AssemblyFixture(typeof(Notificaciones.Tests.Infrastructure.NotificacionesDb))]

namespace Notificaciones.Tests.Infrastructure;

/// <summary>PostgreSQL con los esquemas "control" y "notificacion" migrados, cada uno con su usuario.</summary>
public sealed class NotificacionesDb : IAsyncLifetime
{
    private readonly PostgresReto _postgres = new();

    public string CadenaNotificaciones => _postgres.CadenaPara("notificacion_svc");

    public string CadenaControl => _postgres.CadenaPara("control_svc");

    public async ValueTask InitializeAsync()
    {
        await _postgres.IniciarAsync();

        var services = new ServiceCollection().AddLogging();
        services.AddControlInfrastructure(new ConfigurationBuilder()
            .AddInMemoryCollection([new("ConnectionStrings:Control", CadenaControl)]).Build());
        await using (var sp = services.BuildServiceProvider())
        {
            await ControlInfrastructureExtensions.InicializarBaseDeDatosAsync(sp, CancellationToken.None);
        }

        await using var db = new NotificacionesDbContext(((DbContextOptionsBuilder<NotificacionesDbContext>)NotificacionesDbContext.Configurar(
            new DbContextOptionsBuilder<NotificacionesDbContext>(), CadenaNotificaciones)).Options);
        await db.MigrarConCandadoAsync(CancellationToken.None);
    }

    /// <summary>Una carga ya Finalizado en Control, lista para pasar a Notificado.</summary>
    public async Task<long> CrearCargaFinalizadaAsync()
    {
        await using var conexion = new NpgsqlConnection(CadenaControl);
        return await conexion.ExecuteScalarAsync<long>(
            """
            INSERT INTO control.carga_archivo (nombre_archivo, tamano_bytes, usuario, estado, fecha_registro, fecha_fin)
            VALUES ('a.xlsx', 1, 'ana@reto.local', 'Finalizado', now(), now()) RETURNING id
            """);
    }

    public async Task<string> EstadoAsync(long idCarga)
    {
        await using var conexion = new NpgsqlConnection(CadenaControl);
        return await conexion.QuerySingleAsync<string>("SELECT estado FROM control.carga_archivo WHERE id = @idCarga", new { idCarga });
    }

    public ValueTask DisposeAsync() => _postgres.DisposeAsync();
}
