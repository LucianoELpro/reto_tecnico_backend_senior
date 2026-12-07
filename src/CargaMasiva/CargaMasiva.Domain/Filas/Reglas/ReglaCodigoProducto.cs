namespace CargaMasiva.Domain.Filas.Reglas;

public sealed class ReglaCodigoProducto : IReglaFila
{
    public const int LargoMaximo = 50;

    public string? Aplicar(FilaEnLimpieza fila)
    {
        ArgumentNullException.ThrowIfNull(fila);
        if (fila.CodigoProducto.Length == 0)
        {
            return "CodigoProducto vacío";
        }

        if (fila.CodigoProducto.Length > LargoMaximo)
        {
            return $"CodigoProducto supera {LargoMaximo} caracteres";
        }

        fila.CodigoProducto = fila.CodigoProducto.ToUpperInvariant();
        return null;
    }
}
