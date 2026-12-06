using System.ComponentModel.DataAnnotations;

namespace Auth.Infrastructure.Security;

/// <summary>Sección "Jwt" de la configuración. Se valida al arrancar: si falta algo, la API no levanta.</summary>
internal sealed class JwtOptions
{
    public const string Seccion = "Jwt";

    [Required]
    public string Emisor { get; init; } = "reto-auth";

    [Required]
    public string Audiencia { get; init; } = "reto-api";

    [Range(1, 60)]
    public int MinutosAcceso { get; init; } = 15;

    /// <summary>Archivo PEM con la llave privada RSA. Se genera con scripts/generar-llaves.ps1.</summary>
    [Required]
    public string RutaLlavePrivada { get; init; } = string.Empty;
}
