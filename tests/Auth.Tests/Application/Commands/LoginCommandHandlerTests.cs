using Auth.Application.Common;
using Auth.Application.Commands.Login;
using Auth.Domain.Usuarios;
using Auth.Tests.Fakes;
using BuildingBlocks.Application.Results;
using Microsoft.Extensions.Time.Testing;

namespace Auth.Tests.Application.Commands;

public sealed class LoginCommandHandlerTests
{
    private const string Correo = "cargador@reto.local";

    private readonly FakeTimeProvider _reloj = new(new DateTimeOffset(2026, 12, 5, 10, 0, 0, TimeSpan.Zero));
    private readonly FakeUsuarioRepository _usuarios = new();
    private readonly FakeRefreshTokenRepository _tokens = new();
    private readonly FakePasswordVerifier _verificador = new();
    private readonly FakeUnitOfWork _uow = new();
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _usuarios.Usuarios.Add(new Usuario(Correo, "hash-irrelevante", ["cargas:crear"]));
        _handler = new LoginCommandHandler(
            _usuarios, _tokens, _verificador, new FakeTokenGenerator(_reloj), _uow, _reloj);
    }

    [Fact]
    public async Task Login_CredencialesValidas_DevuelveTokens()
    {
        var result = await _handler.HandleAsync(
            new LoginCommand(Correo, FakePasswordVerifier.PasswordCorrecta), TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        result.Value.AccessToken.ShouldBe($"access-{Correo}");
        result.Value.RefreshToken.ShouldBe("refresh-1");
        result.Value.ExpiraEn.ShouldBe(_reloj.GetUtcNow().AddMinutes(15));

        var guardado = _tokens.Tokens.ShouldHaveSingleItem();
        guardado.TokenHash.ShouldBe("hash:refresh-1"); // nunca el token en claro
        guardado.EstaActivo(_reloj.GetUtcNow()).ShouldBeTrue();
        _uow.Guardados.ShouldBe(1);
    }

    [Fact]
    public async Task Login_PasswordIncorrecto_DevuelveUnauthorized()
    {
        var result = await _handler.HandleAsync(
            new LoginCommand(Correo, "otra"), TestContext.Current.CancellationToken);

        result.Error.ShouldBe(AuthErrors.CredencialesInvalidas);
        result.Error!.Type.ShouldBe(ErrorType.Unauthorized);
        _tokens.Tokens.ShouldBeEmpty();
        _uow.Guardados.ShouldBe(0);
    }

    [Fact]
    public async Task Login_CorreoInexistente_MismoErrorYVerificaIgual()
    {
        var result = await _handler.HandleAsync(
            new LoginCommand("nadie@reto.local", FakePasswordVerifier.PasswordCorrecta),
            TestContext.Current.CancellationToken);

        // Mismo error que con password incorrecto: no revela si el correo existe.
        result.Error.ShouldBe(AuthErrors.CredencialesInvalidas);
        // Y se verifica igual, para que el tiempo de respuesta tampoco lo revele.
        _verificador.Llamadas.ShouldBe(1);
    }
}
