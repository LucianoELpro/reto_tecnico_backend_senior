namespace CargaMasiva.Domain.Filas.Reglas;

/// <summary>Estado intermedio mientras las reglas limpian la fila. Cada regla lee y completa lo suyo.</summary>
public sealed class FilaEnLimpieza(FilaCruda cruda)
{
    public FilaCruda Cruda { get; } = cruda;

    public string Periodo { get; set; } = cruda.Periodo?.Trim() ?? string.Empty;

    public string CodigoProducto { get; set; } = cruda.CodigoProducto?.Trim() ?? string.Empty;

    public string NombreProducto { get; set; } = cruda.NombreProducto?.Trim() ?? string.Empty;

    public string PrecioTexto { get; set; } = cruda.Precio?.Trim() ?? string.Empty;

    public Periodo? PeriodoValido { get; set; }

    public decimal Precio { get; set; }
}
