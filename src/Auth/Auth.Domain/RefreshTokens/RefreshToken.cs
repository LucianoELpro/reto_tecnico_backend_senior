namespace Auth.Domain.RefreshTokens;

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

    public static RefreshToken Emitir(string tokenHash, long usuarioId, Guid familiaId, DateTimeOffset ahora)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        return new RefreshToken(tokenHash, usuarioId, familiaId, ahora);
    }

    public bool EstaActivo(DateTimeOffset ahora) => !FueRevocado && ahora < ExpiraEn;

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
