using System.ComponentModel.DataAnnotations;

namespace Gateway.Api.Security;

/// <summary>
/// Sección "Jwt": lo necesario para VERIFICAR tokens. El Gateway solo tiene la llave pública:
/// puede comprobar una firma, pero no fabricar tokens.
/// </summary>
internal sealed class JwtOptions
{
    public const string Seccion = "Jwt";

    [Required]
    public string Emisor { get; init; } = "reto-auth";

    [Required]
    public string Audiencia { get; init; } = "reto-api";

    /// <summary>Archivo PEM con la llave pública RSA (scripts/generar-llaves.ps1).</summary>
    [Required]
    public string RutaLlavePublica { get; init; } = string.Empty;
}
