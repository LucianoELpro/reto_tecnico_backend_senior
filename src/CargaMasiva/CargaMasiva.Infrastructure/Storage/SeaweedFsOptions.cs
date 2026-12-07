using System.ComponentModel.DataAnnotations;

namespace CargaMasiva.Infrastructure.Storage;

internal sealed class SeaweedFsOptions
{
    public const string Seccion = "SeaweedFs";

    [Required]
    public Uri UrlFiler { get; init; } = new("http://localhost:8888");
}
