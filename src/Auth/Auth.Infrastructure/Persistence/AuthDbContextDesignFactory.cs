using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Auth.Infrastructure.Persistence;

/// <summary>
/// Solo para <c>dotnet ef migrations add</c>: crea el contexto sin arrancar la API.
/// Generar una migración no se conecta a la base, por eso la cadena no lleva credenciales.
/// </summary>
internal sealed class AuthDbContextDesignFactory : IDesignTimeDbContextFactory<AuthDbContext>
{
    public AuthDbContext CreateDbContext(string[] args) =>
        new(((DbContextOptionsBuilder<AuthDbContext>)AuthDbContext.Configurar(
            new DbContextOptionsBuilder<AuthDbContext>(), "Host=localhost;Database=reto")).Options);
}
