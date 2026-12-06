using BuildingBlocks.Persistence.DependencyInjection;
using Control.Domain.Cargas;
using Microsoft.EntityFrameworkCore;

namespace Control.Infrastructure.Persistence;

/// <summary>Acceso a las tablas del esquema "control" (escritura). Las lecturas van por Dapper.</summary>
internal sealed class ControlDbContext(DbContextOptions<ControlDbContext> options) : DbContext(options)
{
    public const string Esquema = "control";

    public DbSet<CargaArchivo> Cargas => Set<CargaArchivo>();

    /// <summary>Configuración única, compartida por la app y por las herramientas de migración.</summary>
    public static DbContextOptionsBuilder Configurar(DbContextOptionsBuilder builder, string connectionString) =>
        builder
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migraciones", Esquema))
            .UseSnakeCaseNamingConvention();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Esquema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ControlDbContext).Assembly);
        modelBuilder.ConfigurarOutbox();
    }
}
