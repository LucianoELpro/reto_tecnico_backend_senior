using Auth.Application.Abstractions.Security;
using Auth.Domain.Usuarios;
using Microsoft.AspNetCore.Identity;

namespace Auth.Infrastructure.Security;

internal sealed class PasswordVerifier : IPasswordVerifier
{
    private readonly PasswordHasher<Usuario> _hasher = new();
    private readonly string _hashDeRelleno;

    public PasswordVerifier() => _hashDeRelleno = Hashear(Guid.NewGuid().ToString());

    public bool Verificar(Usuario? usuario, string password)
    {
        var resultado = _hasher.VerifyHashedPassword(usuario!, usuario?.PasswordHash ?? _hashDeRelleno, password);
        return usuario is not null && resultado != PasswordVerificationResult.Failed;
    }

    public string Hashear(string password) => _hasher.HashPassword(null!, password);
}
