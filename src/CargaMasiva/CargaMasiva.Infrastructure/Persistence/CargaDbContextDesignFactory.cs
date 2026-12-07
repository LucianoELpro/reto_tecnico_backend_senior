using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CargaMasiva.Infrastructure.Persistence;

internal sealed class CargaDbContextDesignFactory : IDesignTimeDbContextFactory<CargaDbContext>
{
    public CargaDbContext CreateDbContext(string[] args) =>
        new(((DbContextOptionsBuilder<CargaDbContext>)CargaDbContext.Configurar(
            new DbContextOptionsBuilder<CargaDbContext>(), "Host=localhost;Database=reto")).Options);
}
