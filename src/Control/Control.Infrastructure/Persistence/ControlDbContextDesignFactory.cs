using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Control.Infrastructure.Persistence;

/// <summary>
/// Solo para <c>dotnet ef migrations add</c>: crea el contexto sin arrancar la API.
/// Generar una migración no se conecta a la base, por eso la cadena no lleva credenciales.
/// </summary>
internal sealed class ControlDbContextDesignFactory : IDesignTimeDbContextFactory<ControlDbContext>
{
    public ControlDbContext CreateDbContext(string[] args) =>
        new(((DbContextOptionsBuilder<ControlDbContext>)ControlDbContext.Configurar(
            new DbContextOptionsBuilder<ControlDbContext>(), "Host=localhost;Database=reto")).Options);
}
