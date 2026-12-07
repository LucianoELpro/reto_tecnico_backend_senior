using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Auth.Infrastructure.Persistence;

internal sealed class AuthDbContextDesignFactory : IDesignTimeDbContextFactory<AuthDbContext>
{
    public AuthDbContext CreateDbContext(string[] args) =>
        new(((DbContextOptionsBuilder<AuthDbContext>)AuthDbContext.Configurar(
            new DbContextOptionsBuilder<AuthDbContext>(), "Host=localhost;Database=reto")).Options);
}
