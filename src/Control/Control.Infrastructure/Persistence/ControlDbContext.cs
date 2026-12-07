using BuildingBlocks.Persistence.DependencyInjection;
using Control.Application.Abstractions.Persistence;
using Control.Domain.Cargas;
using Microsoft.EntityFrameworkCore;

namespace Control.Infrastructure.Persistence;

internal sealed class ControlDbContext(DbContextOptions<ControlDbContext> options) : DbContext(options), IUnitOfWork
{
    public const string Esquema = "control";

    public DbSet<CargaArchivo> Cargas => Set<CargaArchivo>();

    public static DbContextOptionsBuilder Configurar(DbContextOptionsBuilder builder, string connectionString) =>
        builder
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migraciones", Esquema))
            .UseSnakeCaseNamingConvention();

    public Task GuardarAsync(CancellationToken cancellationToken) => SaveChangesAsync(cancellationToken);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Esquema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ControlDbContext).Assembly);
        modelBuilder.ConfigurarOutbox();
    }
}
