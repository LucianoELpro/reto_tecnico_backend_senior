using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Control.Infrastructure.Persistence;

internal sealed class ControlDbContextDesignFactory : IDesignTimeDbContextFactory<ControlDbContext>
{
    public ControlDbContext CreateDbContext(string[] args) =>
        new(((DbContextOptionsBuilder<ControlDbContext>)ControlDbContext.Configurar(
            new DbContextOptionsBuilder<ControlDbContext>(), "Host=localhost;Database=reto")).Options);
}
