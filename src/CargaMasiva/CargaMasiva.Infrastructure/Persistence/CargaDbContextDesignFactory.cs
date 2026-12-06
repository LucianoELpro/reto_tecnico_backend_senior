using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CargaMasiva.Infrastructure.Persistence;

/// <summary>Solo para <c>dotnet ef migrations add</c>: no se conecta a la base, por eso la cadena no lleva credenciales.</summary>
internal sealed class CargaDbContextDesignFactory : IDesignTimeDbContextFactory<CargaDbContext>
{
    public CargaDbContext CreateDbContext(string[] args) =>
        new(((DbContextOptionsBuilder<CargaDbContext>)CargaDbContext.Configurar(
            new DbContextOptionsBuilder<CargaDbContext>(), "Host=localhost;Database=reto")).Options);
}
