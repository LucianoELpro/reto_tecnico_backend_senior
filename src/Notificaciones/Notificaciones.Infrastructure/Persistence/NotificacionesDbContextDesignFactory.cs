using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Notificaciones.Infrastructure.Persistence;

internal sealed class NotificacionesDbContextDesignFactory : IDesignTimeDbContextFactory<NotificacionesDbContext>
{
    public NotificacionesDbContext CreateDbContext(string[] args) =>
        new(((DbContextOptionsBuilder<NotificacionesDbContext>)NotificacionesDbContext.Configurar(
            new DbContextOptionsBuilder<NotificacionesDbContext>(), "Host=localhost;Database=reto")).Options);
}
