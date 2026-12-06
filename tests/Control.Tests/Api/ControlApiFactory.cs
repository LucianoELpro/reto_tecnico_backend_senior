using System.Security.Cryptography;
using Control.Application.Abstractions.Storage;
using Control.Tests.Fakes;
using Control.Tests.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Control.Tests.Api;

/// <summary>Control.Api real (PostgreSQL y RabbitMQ en contenedores) con el almacenamiento simulado y su propia llave de prueba.</summary>
public sealed class ControlApiFactory(ControlDb db, RabbitControl rabbit) : WebApplicationFactory<Program>
{
    private readonly RSA _rsa = RSA.Create(2048);
    private readonly string _rutaPublica = Path.GetTempFileName();

    public FakeAlmacenamiento Almacenamiento { get; } = new();

    public string CrearToken(string correo, params string[] permisos) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "reto-auth",
            Audience = "reto-api",
            Expires = DateTime.UtcNow.AddMinutes(5),
            Claims = new Dictionary<string, object>(StringComparer.Ordinal)
            {
                ["sub"] = "1",
                ["email"] = correo,
                ["permisos"] = permisos,
            },
            SigningCredentials = new SigningCredentials(new RsaSecurityKey(_rsa), SecurityAlgorithms.RsaSha256),
        });

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        File.WriteAllText(_rutaPublica, _rsa.ExportSubjectPublicKeyInfoPem());
        builder.UseEnvironment("Testing");
        builder.UseSetting("Jwt:RutaLlavePublica", _rutaPublica);
        builder.UseSetting("ConnectionStrings:Control", db.CadenaControl);
        builder.UseSetting("SeaweedFs:UrlFiler", "http://127.0.0.1:1");
        foreach (var (clave, valor) in rabbit.Rabbit.Configuracion())
        {
            builder.UseSetting(clave, valor);
        }

        builder.ConfigureTestServices(s => s.AddSingleton<IAlmacenamientoArchivos>(Almacenamiento));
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
