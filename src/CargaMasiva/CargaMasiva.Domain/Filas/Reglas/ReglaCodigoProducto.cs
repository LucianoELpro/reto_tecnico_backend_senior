namespace CargaMasiva.Domain.Filas.Reglas;

/// <summary>El código es obligatorio y se guarda en mayúsculas: " p0117 " y "P0117" son el mismo producto.</summary>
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
