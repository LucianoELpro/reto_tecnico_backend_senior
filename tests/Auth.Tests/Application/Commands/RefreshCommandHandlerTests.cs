using Auth.Application.Common;
using Auth.Application.Commands.Login;
using Auth.Application.Commands.Refresh;
using Auth.Domain.RefreshTokens;
using Auth.Domain.Usuarios;
using Auth.Tests.Fakes;
using Microsoft.Extensions.Time.Testing;

namespace Auth.Tests.Application.Commands;

public sealed class RefreshCommandHandlerTests
{
    private readonly FakeTimeProvider _reloj = new(new DateTimeOffset(2026, 12, 5, 10, 0, 0, TimeSpan.Zero));
    private readonly FakeRefreshTokenRepository _tokens = new();
    private readonly FakeUnitOfWork _uow = new();
    private readonly LoginCommandHandler _login;
    private readonly RefreshCommandHandler _refresh;

    public RefreshCommandHandlerTests()
    {
        var usuarios = new FakeUsuarioRepository();
        usuarios.Usuarios.Add(new Usuario("cargador@reto.local", "hash-irrelevante", ["cargas:crear"]));
        var generador = new FakeTokenGenerator(_reloj);

        _login = new LoginCommandHandler(usuarios, _tokens, new FakePasswordVerifier(), generador, _uow, _reloj);
        _refresh = new RefreshCommandHandler(usuarios, _tokens, generador, _uow, _reloj);
    }

    [Fact]
    public async Task Refresh_TokenActivo_RotaYDevuelveNuevoPar()
    {
        var login = await IniciarSesionAsync();
        _reloj.Advance(TimeSpan.FromMinutes(20));

        var result = await _refresh.HandleAsync(new RefreshCommand(login.RefreshToken), Ct);

        result.IsSuccess.ShouldBeTrue();
        result.Value.RefreshToken.ShouldBe("refresh-2");
        var original = _tokens.Tokens.Single(t => t.TokenHash == "hash:refresh-1");
        original.ReemplazadoPor.ShouldBe("hash:refresh-2");
        original.EstaActivo(_reloj.GetUtcNow()).ShouldBeFalse();
        Activo("hash:refresh-2").ShouldBeTrue();
    }

    [Fact]
    public async Task Refresh_TokenYaRotado_RevocaCadenaYDevuelveUnauthorized()
    {
        var login = await IniciarSesionAsync();
        await _refresh.HandleAsync(new RefreshCommand(login.RefreshToken), Ct); // uso legítimo → refresh-2

        // Alguien reutiliza refresh-1 (ya rotado): token robado.
        var result = await _refresh.HandleAsync(new RefreshCommand(login.RefreshToken), Ct);

        result.Error.ShouldBe(AuthErrors.RefreshInvalido);
        _tokens.FamiliasRevocadas.ShouldHaveSingleItem();
        Activo("hash:refresh-2").ShouldBeFalse(); // el sucesor legítimo también cae
    }

    [Fact]
    public async Task Refresh_TokenExpirado_DevuelveUnauthorizedSinRevocarCadena()
    {
        var login = await IniciarSesionAsync();
        _reloj.Advance(RefreshToken.Vigencia);

        var result = await _refresh.HandleAsync(new RefreshCommand(login.RefreshToken), Ct);

        result.Error.ShouldBe(AuthErrors.RefreshInvalido);
        _tokens.FamiliasRevocadas.ShouldBeEmpty();
    }

    [Fact]
    public async Task Refresh_OtraPeticionRotoPrimero_DevuelveUnauthorized()
    {
        var login = await IniciarSesionAsync();
        _uow.SimularConflicto = true;

        var result = await _refresh.HandleAsync(new RefreshCommand(login.RefreshToken), Ct);

        result.Error.ShouldBe(AuthErrors.RefreshInvalido);
    }

    [Fact]
    public async Task Refresh_TokenDesconocido_DevuelveUnauthorized()
    {
        var result = await _refresh.HandleAsync(new RefreshCommand("inventado"), Ct);

        result.Error.ShouldBe(AuthErrors.RefreshInvalido);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private bool Activo(string hash) => _tokens.Tokens.Single(t => t.TokenHash == hash).EstaActivo(_reloj.GetUtcNow());

    private async Task<TokenResponse> IniciarSesionAsync()
    {
        var result = await _login.HandleAsync(
            new LoginCommand("cargador@reto.local", FakePasswordVerifier.PasswordCorrecta), Ct);
        return result.Value;
    }
}
