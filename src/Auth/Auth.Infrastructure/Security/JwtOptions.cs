using System.ComponentModel.DataAnnotations;

namespace Auth.Infrastructure.Security;

internal sealed class JwtOptions
{
    public const string Seccion = "Jwt";

    [Required]
    public string Emisor { get; init; } = "reto-auth";

    [Required]
    public string Audiencia { get; init; } = "reto-api";

    [Range(1, 60)]
    public int MinutosAcceso { get; init; } = 15;

    [Required]
    public string RutaLlavePrivada { get; init; } = string.Empty;
}
