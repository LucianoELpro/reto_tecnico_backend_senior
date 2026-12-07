namespace Auth.Infrastructure.Persistence.Seed;

internal sealed class SemillaOptions
{
    public const string Seccion = "Semilla";

    public bool Habilitada { get; init; }

    public string PasswordCargador { get; init; } = string.Empty;

    public string PasswordLector { get; init; } = string.Empty;

    public bool EsValida() =>
        !Habilitada || (!string.IsNullOrWhiteSpace(PasswordCargador) && !string.IsNullOrWhiteSpace(PasswordLector));
}
