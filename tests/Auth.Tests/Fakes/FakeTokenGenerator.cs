using Auth.Application.Abstractions.Security;
using Auth.Domain.Usuarios;

namespace Auth.Tests.Fakes;

/// <summary>Determinista: refresh-1, refresh-2…; el hash es "hash:" + token.</summary>
internal sealed class FakeTokenGenerator(TimeProvider timeProvider) : ITokenGenerator
{
    private int _emitidos;

    public TokenAcceso GenerarAcceso(Usuario usuario) =>
        new($"access-{usuario.Correo}", timeProvider.GetUtcNow().AddMinutes(15));

    public string GenerarRefresh() => $"refresh-{++_emitidos}";

    public string Hashear(string refreshToken) => $"hash:{refreshToken}";
}
