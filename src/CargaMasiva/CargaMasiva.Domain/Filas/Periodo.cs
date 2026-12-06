using System.Globalization;

namespace CargaMasiva.Domain.Filas;

/// <summary>
/// Objeto de valor: un mes en formato AAAA-MM (mes 01 a 12).
/// Si existe un Periodo, es válido: se acaban los textos sueltos que "deberían" ser periodos.
/// </summary>
public sealed record Periodo
{
    private Periodo(string valor) => Valor = valor;

    public string Valor { get; }

    public static bool TryCrear(string? texto, out Periodo? periodo)
    {
        periodo = null;
        var limpio = texto?.Trim();
        if (limpio is not { Length: 7 } || limpio[4] != '-')
        {
            return false;
        }

        if (!int.TryParse(limpio.AsSpan(0, 4), NumberStyles.None, CultureInfo.InvariantCulture, out var anio)
            || !int.TryParse(limpio.AsSpan(5, 2), NumberStyles.None, CultureInfo.InvariantCulture, out var mes)
            || anio < 1900 || mes is < 1 or > 12)
        {
            return false;
        }

        periodo = new Periodo(limpio);
        return true;
    }

    public override string ToString() => Valor;
}
