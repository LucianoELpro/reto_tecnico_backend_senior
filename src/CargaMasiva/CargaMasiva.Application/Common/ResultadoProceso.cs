namespace CargaMasiva.Application.Common;

/// <summary>Cómo terminó una carga. Viaja como texto en carga.finalizada.</summary>
public enum ResultadoProceso
{
    Finalizado,
    Rechazada,
    Bloqueada,
    Fallida,
}
