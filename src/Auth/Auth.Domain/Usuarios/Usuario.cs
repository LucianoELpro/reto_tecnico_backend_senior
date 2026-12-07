namespace Auth.Domain.Usuarios;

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

    private Usuario()
    {
        Correo = null!;
        PasswordHash = null!;
    }

    public long Id { get; private set; }

    public string Correo { get; private set; }

    public string PasswordHash { get; private set; }

    public IReadOnlyCollection<string> Permisos => _permisos.AsReadOnly();

    public static string NormalizarCorreo(string correo)
    {
        ArgumentNullException.ThrowIfNull(correo);
#pragma warning disable CA1308 // Los correos se guardan en minúsculas por convención, no es una comparación. Lucho
        return correo.Trim().ToLowerInvariant();
#pragma warning restore CA1308
    }
}
