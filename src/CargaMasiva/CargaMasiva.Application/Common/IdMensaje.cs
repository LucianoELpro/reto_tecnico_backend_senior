using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace CargaMasiva.Application.Common;

public static class IdMensaje
{
    public static Guid Para(string tipo, long idCarga)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes($"{tipo}:{idCarga.ToString(CultureInfo.InvariantCulture)}"));
        return new Guid(hash.AsSpan(0, 16));
    }
}
