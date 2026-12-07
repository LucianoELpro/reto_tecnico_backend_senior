using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BuildingBlocks.Web.Security;

internal sealed class LlaveDeVerificacion : IDisposable
{
    private readonly RSA _rsa;

    public LlaveDeVerificacion(IOptions<JwtVerificacionOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        _rsa = RSA.Create();
        _rsa.ImportFromPem(File.ReadAllText(options.Value.RutaLlavePublica));
        Llave = new RsaSecurityKey(_rsa);
    }

    public SecurityKey Llave { get; }

    public void Dispose() => _rsa.Dispose();
}
