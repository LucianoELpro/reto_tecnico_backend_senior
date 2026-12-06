using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Notificaciones.Infrastructure.Persistence;

/// <summary>Solo para <c>dotnet ef migrations add</c>: no se conecta a la base, por eso la cadena no lleva credenciales.</summary>
internal sealed class NotificacionesDbContextDesignFactory : IDesignTimeDbContextFactory<NotificacionesDbContext>
{
    public NotificacionesDbContext CreateDbContext(string[] args) =>
        new(((DbContextOptionsBuilder<NotificacionesDbContext>)NotificacionesDbContext.Configurar(
            new DbContextOptionsBuilder<NotificacionesDbContext>(), "Host=localhost;Database=reto")).Options);
}
