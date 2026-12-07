namespace CargaMasiva.Domain.Filas.Reglas;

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
