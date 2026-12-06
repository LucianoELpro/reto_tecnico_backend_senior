using Auth.Domain.Usuarios;
using Auth.Infrastructure.Security;

namespace Auth.Tests.Infrastructure;

public sealed class PasswordVerifierTests
{
    private readonly PasswordVerifier _verificador = new();

    [Fact]
    public void Verificar_PasswordCorrecto_True()
    {
        var usuario = new Usuario("a@reto.local", _verificador.Hashear("Secreta1!"), []);

        _verificador.Verificar(usuario, "Secreta1!").ShouldBeTrue();
    }

    [Fact]
    public void Verificar_PasswordIncorrecto_False()
    {
        var usuario = new Usuario("a@reto.local", _verificador.Hashear("Secreta1!"), []);

        _verificador.Verificar(usuario, "otra").ShouldBeFalse();
    }

    [Fact]
    public void Verificar_UsuarioNulo_FalseSinLanzar()
    {
        _verificador.Verificar(null, "Secreta1!").ShouldBeFalse();
    }

    [Fact]
    public void Hashear_NoGuardaLaContrasenaEnClaro()
    {
        var hash = _verificador.Hashear("Secreta1!");

        hash.ShouldNotContain("Secreta1!");
        hash.ShouldNotBe(_verificador.Hashear("Secreta1!")); // sal aleatoria
    }
}
