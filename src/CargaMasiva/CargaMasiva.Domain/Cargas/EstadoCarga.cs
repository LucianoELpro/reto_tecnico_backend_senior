namespace CargaMasiva.Domain.Cargas;

/// <summary>
/// Estados de una carga (copia del de Control, a propósito): los servicios no comparten dominio,
/// solo los nombres que viajan al procedimiento control.sp_transicionar_estado.
/// </summary>
public enum EstadoCarga
{
    Pendiente,
    EnProceso,
    Cargado,
    Finalizado,
    Notificado,
    Rechazada,
    Bloqueada,
    Fallida,
}
