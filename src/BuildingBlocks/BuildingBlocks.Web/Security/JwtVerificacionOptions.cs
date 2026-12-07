using System.ComponentModel.DataAnnotations;

namespace BuildingBlocks.Web.Security;

public sealed class JwtVerificacionOptions
{
    public const string Seccion = "Jwt";

    [Required]
    public string Emisor { get; init; } = "reto-auth";

    [Required]
    public string Audiencia { get; init; } = "reto-api";

    [Required]
    public string RutaLlavePublica { get; init; } = string.Empty;
}
