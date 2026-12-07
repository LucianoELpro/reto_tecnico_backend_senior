using BuildingBlocks.Persistence.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace CargaMasiva.Infrastructure.Persistence;

internal sealed class CargaDbContext(DbContextOptions<CargaDbContext> options) : DbContext(options)
{
    public const string Esquema = "carga";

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
