using System.ComponentModel.DataAnnotations;

namespace CargaMasiva.Infrastructure.Storage;

/// <summary>Sección "SeaweedFs": dirección del filer.</summary>
internal sealed class SeaweedFsOptions
{
    public const string Seccion = "SeaweedFs";

    [Required]
    public Uri UrlFiler { get; init; } = new("http://localhost:8888");
}
