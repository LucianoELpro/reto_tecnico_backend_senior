namespace CargaMasiva.Domain.Filas.Reglas;

/// <summary>El periodo es obligatorio y debe ser AAAA-MM con mes 01 a 12.</summary>
public sealed class ReglaPeriodo : IReglaFila
{
    public string? Aplicar(FilaEnLimpieza fila)
    {
        ArgumentNullException.ThrowIfNull(fila);
        if (fila.Periodo.Length == 0)
        {
            return "Periodo vacío";
        }

        if (!Periodo.TryCrear(fila.Periodo, out var periodo))
        {
            return $"Periodo inválido: '{fila.Periodo}' (se espera AAAA-MM)";
        }

        fila.PeriodoValido = periodo;
        return null;
    }
}
