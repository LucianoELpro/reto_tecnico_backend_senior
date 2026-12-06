using Auth.Application.Abstractions.Persistence;
using Auth.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Persistence.Repositories;

internal sealed class UsuarioRepository(AuthDbContext db) : IUsuarioRepository
{
    public Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken)
    {
        var normalizado = Usuario.NormalizarCorreo(correo);
        return db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Correo == normalizado, cancellationToken);
    }

    public Task<Usuario?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken) =>
        db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
}
