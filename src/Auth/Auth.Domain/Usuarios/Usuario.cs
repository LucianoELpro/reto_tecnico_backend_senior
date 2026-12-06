namespace Auth.Domain.Usuarios;

/// <summary>Persona que puede iniciar sesión. Sus permisos viajan como claims en el JWT.</summary>
public sealed class Usuario
{
    private readonly List<string> _permisos = [];

    public Usuario(string correo, string passwordHash, IEnumerable<string> permisos)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(correo);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        ArgumentNullException.ThrowIfNull(permisos);

        Correo = NormalizarCorreo(correo);
        PasswordHash = passwordHash;
        _permisos.AddRange(permisos.Distinct(StringComparer.Ordinal));
    }

    // Lo usa EF Core para materializar desde la base de datos.
    private Usuario()
    {
        Correo = null!;
        PasswordHash = null!;
    }

    public long Id { get; private set; }

    /// <summary>Siempre normalizado: "Ana@Reto.local " y "ana@reto.local" son el mismo usuario.</summary>
    public string Correo { get; private set; }

    public string PasswordHash { get; private set; }

    public IReadOnlyCollection<string> Permisos => _permisos.AsReadOnly();

    /// <summary>Forma canónica del correo: sin espacios y en minúsculas.</summary>
    public static string NormalizarCorreo(string correo)
    {
        ArgumentNullException.ThrowIfNull(correo);
#pragma warning disable CA1308 // Los correos se guardan en minúsculas por convención, no es una comparación.
        return correo.Trim().ToLowerInvariant();
#pragma warning restore CA1308
    }
}
