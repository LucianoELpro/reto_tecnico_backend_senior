namespace CargaMasiva.Domain.Filas.Reglas;

public sealed class ReglaNombreProducto : IReglaFila
{
    public const string SinNombre = "SIN NOMBRE";

    public const int LargoMaximo = 200;

    public string? Aplicar(FilaEnLimpieza fila)
    {
        ArgumentNullException.ThrowIfNull(fila);
        if (fila.NombreProducto.Length == 0)
        {
            fila.NombreProducto = SinNombre;
        }
        else if (fila.NombreProducto.Length > LargoMaximo)
        {
            fila.NombreProducto = fila.NombreProducto[..LargoMaximo];
        }

        return null;
    }
}
