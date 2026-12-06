using BuildingBlocks.Persistence.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace CargaMasiva.Infrastructure.Persistence;

/// <summary>
/// Esquema "carga". EF Core crea las tablas y migra; el trabajo pesado (reservar periodos, consolidar)
/// lo hacen procedimientos almacenados, porque son operaciones por conjuntos y con reglas de concurrencia.
/// </summary>
internal sealed class CargaDbContext(DbContextOptions<CargaDbContext> options) : DbContext(options)
{
    public const string Esquema = "carga";

    /// <summary>Configuración única, compartida por la app y por las herramientas de migración.</summary>
    public static DbContextOptionsBuilder Configurar(DbContextOptionsBuilder builder, string connectionString) =>
        builder
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migraciones", Esquema))
            .UseSnakeCaseNamingConvention();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Esquema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CargaDbContext).Assembly);
        modelBuilder.ConfigurarOutbox();
        modelBuilder.ConfigurarInbox();
    }
}
