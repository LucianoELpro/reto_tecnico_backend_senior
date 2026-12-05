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

        Correo = correo;
        PasswordHash = passwordHash;
        _permisos.AddRange(permisos.Distinct(StringComparer.Ordinal));
    }

    // Lo usa EF Core (tarea 1.3) para materializar desde la base de datos.
    private Usuario()
    {
        Correo = null!;
        PasswordHash = null!;
    }

    public long Id { get; private set; }

    public string Correo { get; private set; }

    public string PasswordHash { get; private set; }

    public IReadOnlyCollection<string> Permisos => _permisos.AsReadOnly();
}
