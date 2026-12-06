using System.ComponentModel.DataAnnotations;

namespace Control.Application.Common;

/// <summary>Sección "Carga" de la configuración.</summary>
public sealed class OpcionesCarga
{
    public const string Seccion = "Carga";

    /// <summary>10 MB por defecto.</summary>
    [Range(1, long.MaxValue)]
    public long TamanoMaximoBytes { get; init; } = 10_485_760;
}
