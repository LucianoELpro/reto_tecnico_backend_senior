using System.Globalization;

namespace CargaMasiva.Domain.Filas.Reglas;

public sealed class ReglaPrecio : IReglaFila
{
    private const decimal Maximo = 9_999_999_999.99m;

    public string? Aplicar(FilaEnLimpieza fila)
    {
        ArgumentNullException.ThrowIfNull(fila);
        if (fila.PrecioTexto.Length == 0)
        {
            fila.Precio = 0m;
            return null;
        }

        if (!TryLeer(fila.PrecioTexto, out var precio))
        {
            return $"Precio no numérico: '{fila.PrecioTexto}'";
        }

        if (precio < 0)
        {
            return $"Precio negativo: {precio.ToString(CultureInfo.InvariantCulture)}";
        }

        if (precio > Maximo)
        {
            return "Precio fuera de rango";
        }

        fila.Precio = Math.Round(precio, 2, MidpointRounding.AwayFromZero);
        return null;
    }

    private static bool TryLeer(string texto, out decimal valor)
    {
        var limpio = texto.Replace(" ", string.Empty, StringComparison.Ordinal);
        var ultimaComa = limpio.LastIndexOf(',');
        var ultimoPunto = limpio.LastIndexOf('.');
        if (ultimaComa > ultimoPunto)
        {
            limpio = limpio.Replace(".", string.Empty, StringComparison.Ordinal).Replace(',', '.');
        }
        else if (ultimoPunto > ultimaComa)
        {
            limpio = limpio.Replace(",", string.Empty, StringComparison.Ordinal);
        }

        return decimal.TryParse(
            limpio,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent,
            CultureInfo.InvariantCulture,
            out valor);
    }
}
