using System.Security.Cryptography;
using System.Text.Json;
using Auth.Domain.Usuarios;
using Auth.Infrastructure.Security;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Tests.Infrastructure;

public sealed class JwtTokenGeneratorTests : IDisposable
{
    private readonly string _rutaLlave = Path.GetTempFileName();
    private readonly RSA _rsa = RSA.Create(2048);
    private readonly FakeTimeProvider _reloj = new(new DateTimeOffset(2026, 12, 5, 10, 0, 0, TimeSpan.Zero));
    private readonly LlaveDeFirma _llave;
    private readonly JwtTokenGenerator _generador;

    public JwtTokenGeneratorTests()
    {
        File.WriteAllText(_rutaLlave, _rsa.ExportPkcs8PrivateKeyPem());
        var opciones = Options.Create(new JwtOptions { RutaLlavePrivada = _rutaLlave });
        _llave = new LlaveDeFirma(opciones);
        _generador = new JwtTokenGenerator(_llave, opciones, _reloj);
    }

    [Fact]
    public async Task GenerarAcceso_FirmaConRs256YLlevaLosClaims()
    {
        var usuario = new Usuario("cargador@reto.local", "hash", [Permisos.CargasCrear]);

        var acceso = _generador.GenerarAcceso(usuario);

        // Se valida solo con la llave PÚBLICA, como hará el Gateway.
        using var publica = RSA.Create();
        publica.ImportFromPem(_rsa.ExportSubjectPublicKeyInfoPem());
        var validacion = await new JsonWebTokenHandler().ValidateTokenAsync(acceso.Valor, new TokenValidationParameters
        {
            ValidIssuer = "reto-auth",
            ValidAudience = "reto-api",
            IssuerSigningKey = new RsaSecurityKey(publica),
            LifetimeValidator = (_, _, _, _) => true,
        });

        validacion.IsValid.ShouldBeTrue(validacion.Exception?.Message);
        var jwt = (JsonWebToken)validacion.SecurityToken;
        jwt.Alg.ShouldBe(SecurityAlgorithms.RsaSha256);
        jwt.GetClaim(JwtRegisteredClaimNames.Email).Value.ShouldBe("cargador@reto.local");
        jwt.GetPayloadValue<JsonElement>("permisos").ValueKind.ShouldBe(JsonValueKind.Array);
        jwt.ValidTo.ShouldBe(_reloj.GetUtcNow().AddMinutes(15).UtcDateTime);
        acceso.ExpiraEn.ShouldBe(_reloj.GetUtcNow().AddMinutes(15));
    }

    [Fact]
    public void GenerarAcceso_SinPermisos_DevuelveArregloVacio()
    {
        var acceso = _generador.GenerarAcceso(new Usuario("lector@reto.local", "hash", []));

        var permisos = new JsonWebToken(acceso.Valor).GetPayloadValue<JsonElement>("permisos");
        permisos.GetArrayLength().ShouldBe(0);
    }

    [Fact]
    public void GenerarRefresh_EsAleatorioYLargo()
    {
        var a = _generador.GenerarRefresh();
        var b = _generador.GenerarRefresh();

        a.ShouldNotBe(b);
        a.Length.ShouldBe(86); // 64 bytes en Base64Url
    }

    [Fact]
    public void Hashear_EsDeterministaYDe64Caracteres()
    {
        var hash = _generador.Hashear("refresh-1");

        hash.ShouldBe(_generador.Hashear("refresh-1"));
        hash.ShouldNotBe(_generador.Hashear("refresh-2"));
        hash.Length.ShouldBe(64);
    }

    public void Dispose()
    {
        _llave.Dispose();
        _rsa.Dispose();
        File.Delete(_rutaLlave);
    }
}
