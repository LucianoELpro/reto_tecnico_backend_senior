using System.ComponentModel.DataAnnotations;

namespace BuildingBlocks.Web.Security;

/// <summary>
/// Sección "Jwt": lo necesario para VERIFICAR tokens. Gateway, Control y Carga Masiva solo tienen la llave pública:
/// pueden comprobar una firma, pero no fabricar tokens (eso solo lo hace Auth con la privada).
/// </summary>
public sealed class JwtVerificacionOptions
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
