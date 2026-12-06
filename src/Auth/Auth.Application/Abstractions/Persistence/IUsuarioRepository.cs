using Auth.Domain.Usuarios;

namespace Auth.Application.Abstractions.Persistence;

public interface IUsuarioRepository
{
    /// <summary>Busca por correo; normaliza con <see cref="Usuario.NormalizarCorreo"/>.</summary>
    Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken);

    Task<Usuario?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken);
}
