using System.Buffers.Text;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Infrastructure.Security;

/// <summary>
/// La llave privada RSA, cargada una sola vez (singleton). Solo Auth la tiene: por eso solo Auth puede emitir tokens.
/// Los demás servicios verifican con la llave pública.
/// </summary>
internal sealed class LlaveDeFirma : IDisposable
{
    private readonly RSA _rsa;

    public LlaveDeFirma(IOptions<JwtOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        _rsa = RSA.Create();
        _rsa.ImportFromPem(File.ReadAllText(options.Value.RutaLlavePrivada));

        // kid: huella de la llave pública. Permite rotar llaves sin romper los tokens vigentes.
        var kid = Base64Url.EncodeToString(SHA256.HashData(_rsa.ExportSubjectPublicKeyInfo()));
        Credenciales = new SigningCredentials(new RsaSecurityKey(_rsa) { KeyId = kid }, SecurityAlgorithms.RsaSha256);
    }

    public SigningCredentials Credenciales { get; }

    public void Dispose() => _rsa.Dispose();
}
