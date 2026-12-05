namespace Auth.Domain.RefreshTokens;

/// <summary>
/// Refresh token con rotación. Solo se guarda su hash: si roban la base, no roban sesiones.
/// Todos los tokens nacidos de un mismo login comparten <see cref="FamiliaId"/>; si uno ya rotado
/// se vuelve a usar, alguien lo robó y se revoca la familia entera.
/// </summary>
public sealed class RefreshToken
{
    public static readonly TimeSpan Vigencia = TimeSpan.FromDays(7);

    private RefreshToken(string tokenHash, long usuarioId, Guid familiaId, DateTimeOffset ahora)
    {
        TokenHash = tokenHash;
        UsuarioId = usuarioId;
        FamiliaId = familiaId;
        CreadoEn = ahora;
        ExpiraEn = ahora + Vigencia;
    }

    // Lo usa EF Core (tarea 1.3).
    private RefreshToken() => TokenHash = null!;

    public long Id { get; private set; }

    public string TokenHash { get; private set; }

    public long UsuarioId { get; private set; }

    public Guid FamiliaId { get; private set; }

    public DateTimeOffset CreadoEn { get; private set; }

    public DateTimeOffset ExpiraEn { get; private set; }

    public DateTimeOffset? RevocadoEn { get; private set; }

    public string? ReemplazadoPor { get; private set; }

    public bool FueRevocado => RevocadoEn is not null;

    /// <summary>Primer token de una familia nueva (un login).</summary>
    public static RefreshToken Emitir(string tokenHash, long usuarioId, Guid familiaId, DateTimeOffset ahora)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        return new RefreshToken(tokenHash, usuarioId, familiaId, ahora);
    }

    public bool EstaActivo(DateTimeOffset ahora) => !FueRevocado && ahora < ExpiraEn;

    /// <summary>Retira este token y devuelve su sucesor, de la misma familia.</summary>
    public RefreshToken Rotar(string nuevoHash, DateTimeOffset ahora)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nuevoHash);
        if (!EstaActivo(ahora))
        {
            throw new InvalidOperationException("Solo se puede rotar un refresh token activo.");
        }

        RevocadoEn = ahora;
        ReemplazadoPor = nuevoHash;
        return new RefreshToken(nuevoHash, UsuarioId, FamiliaId, ahora);
    }

    public void Revocar(DateTimeOffset ahora) => RevocadoEn ??= ahora;
}
