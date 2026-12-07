using BuildingBlocks.Persistence.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Notificaciones.Infrastructure.Persistence.Tablas;

namespace Notificaciones.Infrastructure.Persistence;

internal sealed class NotificacionesDbContext(DbContextOptions<NotificacionesDbContext> options) : DbContext(options)
{
    public const string Esquema = "notificacion";

    public DbSet<NotificacionEnviada> Enviadas => Set<NotificacionEnviada>();

    public static DbContextOptionsBuilder Configurar(DbContextOptionsBuilder builder, string connectionString) =>
        builder
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migraciones", Esquema))
            .UseSnakeCaseNamingConvention();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Esquema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NotificacionesDbContext).Assembly);
        modelBuilder.ConfigurarInbox();
    }
}
