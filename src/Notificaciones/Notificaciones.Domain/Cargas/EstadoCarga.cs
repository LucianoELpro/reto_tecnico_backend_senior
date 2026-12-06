namespace Notificaciones.Domain.Cargas;

/// <summary>Copia de los estados de Control (a propósito): solo se comparten los nombres que viajan al procedimiento.</summary>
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
