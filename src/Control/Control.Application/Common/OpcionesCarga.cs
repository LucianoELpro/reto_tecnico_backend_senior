using System.ComponentModel.DataAnnotations;

namespace Control.Application.Common;

public sealed class OpcionesCarga
{
    public const string Seccion = "Carga";

    [Range(1, long.MaxValue)]
    public long TamanoMaximoBytes { get; init; } = 10_485_760;
}
