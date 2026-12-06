using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace CargaMasiva.Application.Common;

/// <summary>
/// MessageId determinista: el mismo tipo y la misma carga dan siempre el mismo Guid.
/// Si el procesamiento se repite, el outbox y el inbox reconocen el mensaje como "ya visto".
/// </summary>
public static class IdMensaje
{
    public static Guid Para(string tipo, long idCarga)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes($"{tipo}:{idCarga.ToString(CultureInfo.InvariantCulture)}"));
        return new Guid(hash.AsSpan(0, 16));
    }
}
