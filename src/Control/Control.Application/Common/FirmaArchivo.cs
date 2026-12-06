namespace Control.Application.Common;

/// <summary>
/// La extensión se puede falsificar; el contenido no tanto. Un .xlsx es un ZIP
/// y todo ZIP empieza con los bytes 50 4B 03 04 ("PK..").
/// </summary>
public static class FirmaArchivo
{
    private static readonly byte[] FirmaZip = [0x50, 0x4B, 0x03, 0x04];

    public static bool EsZip(Stream contenido)
    {
        ArgumentNullException.ThrowIfNull(contenido);
        if (!contenido.CanSeek)
        {
            return false;
        }

        var posicion = contenido.Position;
        try
        {
            contenido.Position = 0;
            Span<byte> cabecera = stackalloc byte[4];
            return contenido.ReadAtLeast(cabecera, 4, throwOnEndOfStream: false) == 4 && cabecera.SequenceEqual(FirmaZip);
        }
        finally
        {
            contenido.Position = posicion;
        }
    }
}
