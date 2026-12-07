using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Gateway.Tests;

public sealed class GatewayFactory : WebApplicationFactory<Program>
{
    private readonly RSA _rsa = RSA.Create(2048);
    private readonly string _rutaPublica = Path.GetTempFileName();

    public GatewayFactory() => File.WriteAllText(_rutaPublica, _rsa.ExportSubjectPublicKeyInfoPem());

    public string CrearToken(string emisor = "reto-auth", RSA? llave = null) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = emisor,
            Audience = "reto-api",
            Expires = DateTime.UtcNow.AddMinutes(5),
            Claims = new Dictionary<string, object>(StringComparer.Ordinal) { ["sub"] = "1" },
            SigningCredentials = new SigningCredentials(new RsaSecurityKey(llave ?? _rsa), SecurityAlgorithms.RsaSha256),
        });

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Jwt:RutaLlavePublica", _rutaPublica);
        foreach (var cluster in new[] { "auth", "control", "carga-masiva" })
        {
            builder.UseSetting($"ReverseProxy:Clusters:{cluster}:Destinations:principal:Address", "http://127.0.0.1:1");
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _rsa.Dispose();
            File.Delete(_rutaPublica);
        }
    }
}
