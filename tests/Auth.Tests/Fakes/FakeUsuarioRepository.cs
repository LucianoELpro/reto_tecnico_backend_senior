using Auth.Application.Abstractions.Persistence;
using Auth.Domain.Usuarios;

namespace Auth.Tests.Fakes;

internal sealed class FakeUsuarioRepository : IUsuarioRepository
{
    public List<Usuario> Usuarios { get; } = [];

    public Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken) =>
        Task.FromResult(Usuarios.FirstOrDefault(u => string.Equals(u.Correo, correo, StringComparison.OrdinalIgnoreCase)));

    public Task<Usuario?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken) =>
        Task.FromResult(Usuarios.FirstOrDefault(u => u.Id == id));
}
