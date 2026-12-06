using Auth.Application.Abstractions.Security;
using Auth.Domain.Usuarios;
using Microsoft.AspNetCore.Identity;

namespace Auth.Infrastructure.Security;

/// <summary>
/// Contraseñas con <see cref="PasswordHasher{TUser}"/> de ASP.NET Identity (PBKDF2, lento a propósito).
/// Si el usuario no existe, verifica contra un hash de relleno para tardar lo mismo.
/// </summary>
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

    // El hasher por defecto no usa el usuario para calcular el hash.
    public string Hashear(string password) => _hasher.HashPassword(null!, password);
}
