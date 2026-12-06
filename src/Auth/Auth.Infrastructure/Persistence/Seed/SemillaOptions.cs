namespace Auth.Infrastructure.Persistence.Seed;

/// <summary>
/// Sección "Semilla" de la configuración. Apagada por defecto: en producción no se crean usuarios de demostración.
/// Las contraseñas vienen de la configuración (.env / user-secrets), nunca del código.
/// </summary>
internal sealed class SemillaOptions
{
    public const string Seccion = "Semilla";

    public bool Habilitada { get; init; }

    public string PasswordCargador { get; init; } = string.Empty;

    public string PasswordLector { get; init; } = string.Empty;

    /// <summary>Si está habilitada, las dos contraseñas son obligatorias.</summary>
    public bool EsValida() =>
        !Habilitada || (!string.IsNullOrWhiteSpace(PasswordCargador) && !string.IsNullOrWhiteSpace(PasswordLector));
}
