using System.ComponentModel.DataAnnotations;

namespace Control.Infrastructure.Storage;

/// <summary>Sección "SeaweedFs": dirección del filer (la API HTTP de archivos de SeaweedFS).</summary>
internal sealed class SeaweedFsOptions
{
    public const string Seccion = "SeaweedFs";

    [Required]
    public Uri UrlFiler { get; init; } = new("http://localhost:8888");
}
