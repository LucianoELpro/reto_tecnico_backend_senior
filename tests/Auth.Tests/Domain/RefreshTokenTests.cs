using Auth.Domain.RefreshTokens;

namespace Auth.Tests.Domain;

public sealed class RefreshTokenTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 5, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void RefreshToken_Emitido_EstaActivoHastaQueVence()
    {
        var token = RefreshToken.Emitir("hash-1", usuarioId: 1, Guid.NewGuid(), Ahora);

        token.EstaActivo(Ahora).ShouldBeTrue();
        token.ExpiraEn.ShouldBe(Ahora + RefreshToken.Vigencia);
    }

    [Fact]
    public void RefreshToken_Expirado_NoEstaActivo()
    {
        var token = RefreshToken.Emitir("hash-1", usuarioId: 1, Guid.NewGuid(), Ahora);

        token.EstaActivo(token.ExpiraEn).ShouldBeFalse();
    }

    [Fact]
    public void RefreshToken_Rotar_DejaInactivoYGuardaReemplazo()
    {
        var familia = Guid.NewGuid();
        var token = RefreshToken.Emitir("hash-1", usuarioId: 1, familia, Ahora);
        var despues = Ahora.AddMinutes(30);

        var sucesor = token.Rotar("hash-2", despues);

        token.EstaActivo(despues).ShouldBeFalse();
        token.FueRevocado.ShouldBeTrue();
        token.ReemplazadoPor.ShouldBe("hash-2");
        sucesor.TokenHash.ShouldBe("hash-2");
        sucesor.FamiliaId.ShouldBe(familia);
        sucesor.UsuarioId.ShouldBe(1);
        sucesor.EstaActivo(despues).ShouldBeTrue();
    }

    [Fact]
    public void RefreshToken_RotarUnoInactivo_Lanza()
    {
        var token = RefreshToken.Emitir("hash-1", usuarioId: 1, Guid.NewGuid(), Ahora);
        token.Revocar(Ahora);

        Should.Throw<InvalidOperationException>(() => token.Rotar("hash-2", Ahora));
    }

    [Fact]
    public void RefreshToken_RevocarDosVeces_ConservaLaPrimeraFecha()
    {
        var token = RefreshToken.Emitir("hash-1", usuarioId: 1, Guid.NewGuid(), Ahora);

        token.Revocar(Ahora);
        token.Revocar(Ahora.AddHours(1));

        token.RevocadoEn.ShouldBe(Ahora);
    }
}
