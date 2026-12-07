namespace Control.Domain.Cargas;

public sealed class CargaArchivo
{
    public const int LargoMaximoNombre = 255;

    private CargaArchivo(string nombreArchivo, long tamanoBytes, string usuario, DateTimeOffset fechaRegistro)
    {
        NombreArchivo = nombreArchivo;
        TamanoBytes = tamanoBytes;
        Usuario = usuario;
        Estado = EstadoCarga.Pendiente;
        FechaRegistro = fechaRegistro;
    }

    private CargaArchivo()
    {
        NombreArchivo = null!;
        Usuario = null!;
    }

    public long Id { get; private set; }

    public string NombreArchivo { get; private set; }

    public long TamanoBytes { get; private set; }

    public string Usuario { get; private set; }

    public EstadoCarga Estado { get; private set; }

    public string? RutaArchivo { get; private set; }

    public DateTimeOffset FechaRegistro { get; private set; }

    public DateTimeOffset? FechaFin { get; private set; }

    public static CargaArchivo Crear(string nombreArchivo, long tamanoBytes, string usuario, DateTimeOffset ahora)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombreArchivo);
        ArgumentException.ThrowIfNullOrWhiteSpace(usuario);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tamanoBytes);

        var nombre = LimpiarNombre(nombreArchivo);
        if (nombre.Length is 0 or > LargoMaximoNombre)
        {
            throw new ArgumentException($"El nombre del archivo debe tener entre 1 y {LargoMaximoNombre} caracteres.", nameof(nombreArchivo));
        }

        return new CargaArchivo(nombre, tamanoBytes, usuario.Trim(), ahora);
    }

    public void AsignarRuta(string ruta)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruta);
        RutaArchivo = ruta;
    }

    public static string LimpiarNombre(string nombreArchivo)
    {
        ArgumentNullException.ThrowIfNull(nombreArchivo);
        return Path.GetFileName(nombreArchivo.Replace('\\', '/').Trim()).Trim();
    }
}
