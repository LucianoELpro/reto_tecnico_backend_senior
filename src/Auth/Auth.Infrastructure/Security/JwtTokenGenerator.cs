using System.Buffers.Text;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Auth.Application.Abstractions.Security;
using Auth.Domain.Usuarios;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Infrastructure.Security;

internal sealed class JwtTokenGenerator(LlaveDeFirma llave, IOptions<JwtOptions> options, TimeProvider timeProvider)
    : ITokenGenerator
{
    public const string ClaimPermisos = "permisos";

    // 64 bytes aleatorios = 512 bits: imposible de adivinar por fuerza bruta.
    private const int BytesRefresh = 64;

    private static readonly JsonWebTokenHandler Handler = new();

    public TokenAcceso GenerarAcceso(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        var opciones = options.Value;
        var ahora = timeProvider.GetUtcNow();
        var expira = ahora.AddMinutes(opciones.MinutosAcceso);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = opciones.Emisor,
            Audience = opciones.Audiencia,
            IssuedAt = ahora.UtcDateTime,
            NotBefore = ahora.UtcDateTime,
            Expires = expira.UtcDateTime,
            SigningCredentials = llave.Credenciales,
            Claims = new Dictionary<string, object>(StringComparer.Ordinal)
            {
                [JwtRegisteredClaimNames.Sub] = usuario.Id.ToString(CultureInfo.InvariantCulture),
                [JwtRegisteredClaimNames.Email] = usuario.Correo,
                [JwtRegisteredClaimNames.Jti] = Guid.CreateVersion7().ToString(),
                // Siempre un arreglo JSON, aunque tenga 0 o 1 permiso: el consumidor no tiene que adivinar el tipo.
                [ClaimPermisos] = usuario.Permisos.ToArray(),
            },
        };

        return new TokenAcceso(Handler.CreateToken(descriptor), expira);
    }

    public string GenerarRefresh() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(BytesRefresh));

    // SHA-256 basta: el refresh ya es aleatorio y largo, no hace falta un hash lento como con las contraseñas.
    public string Hashear(string refreshToken)
    {
        ArgumentNullException.ThrowIfNull(refreshToken);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
    }
}
