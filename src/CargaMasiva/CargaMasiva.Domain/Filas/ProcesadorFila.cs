using CargaMasiva.Domain.Filas.Reglas;

namespace CargaMasiva.Domain.Filas;

/// <summary>
/// Pasa una fila cruda por las reglas, en orden. La primera regla que falla decide el motivo.
/// Dominio puro: no sabe de Excel ni de base de datos, por eso se prueba en milisegundos.
/// </summary>
public static class ProcesadorFila
{
    private static readonly IReglaFila[] Reglas =
    [
        new ReglaPeriodo(),
        new ReglaCodigoProducto(),
        new ReglaNombreProducto(),
        new ReglaPrecio(),
    ];

    public static ResultadoFila Procesar(FilaCruda fila)
    {
        ArgumentNullException.ThrowIfNull(fila);

        if (EsVacia(fila))
        {
            return new ResultadoFila.Vacia(fila.NumeroFila);
        }

        var enLimpieza = new FilaEnLimpieza(fila);
        foreach (var regla in Reglas)
        {
            var motivo = regla.Aplicar(enLimpieza);
            if (motivo is not null)
            {
                return new ResultadoFila.Invalida(fila.NumeroFila, motivo, fila);
            }
        }

        return new ResultadoFila.Valida(new ProductoFila(
            fila.NumeroFila, enLimpieza.PeriodoValido!, enLimpieza.CodigoProducto, enLimpieza.NombreProducto, enLimpieza.Precio));
    }

    private static bool EsVacia(FilaCruda fila) =>
        string.IsNullOrWhiteSpace(fila.Periodo)
        && string.IsNullOrWhiteSpace(fila.CodigoProducto)
        && string.IsNullOrWhiteSpace(fila.NombreProducto)
        && string.IsNullOrWhiteSpace(fila.Precio);
}
