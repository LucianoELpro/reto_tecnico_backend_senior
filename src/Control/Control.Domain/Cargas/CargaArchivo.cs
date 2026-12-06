namespace Control.Domain.Cargas;

/// <summary>
/// Un archivo Excel subido por un usuario. Solo nace con <see cref="Crear"/>, siempre válida y en Pendiente.
/// El estado no se cambia desde aquí: lo cambia el procedimiento control.sp_transicionar_estado.
/// </summary>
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

    // Lo usa EF Core para materializar desde la base de datos.
    private CargaArchivo()
    {
        NombreArchivo = null!;
        Usuario = null!;
    }

    public long Id { get; private set; }

    public string NombreArchivo { get; private set; }

    public long TamanoBytes { get; private set; }

    /// <summary>Correo de quien subió el archivo (claim "email" del token).</summary>
    public string Usuario { get; private set; }

    public EstadoCarga Estado { get; private set; }

    /// <summary>Dónde quedó el archivo en el almacenamiento. Nulo hasta que se sube.</summary>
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

    /// <summary>
    /// Solo el nombre, sin carpetas: "../../etc/x.xlsx" queda "x.xlsx".
    /// Así nadie puede escribir fuera de la carpeta de su carga en el almacenamiento.
    /// </summary>
    public static string LimpiarNombre(string nombreArchivo)
    {
        ArgumentNullException.ThrowIfNull(nombreArchivo);
        return Path.GetFileName(nombreArchivo.Replace('\\', '/').Trim()).Trim();
    }
}
