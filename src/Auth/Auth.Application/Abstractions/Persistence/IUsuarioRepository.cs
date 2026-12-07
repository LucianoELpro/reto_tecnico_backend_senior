using Auth.Domain.Usuarios;

namespace Auth.Application.Abstractions.Persistence;

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken);

    Task<Usuario?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken);
}
