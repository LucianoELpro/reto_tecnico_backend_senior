namespace Control.Domain.Cargas;

/// <summary>
/// Estados de una carga. Se guardan como texto con estos mismos nombres.
/// Las transiciones permitidas viven en la base de datos (control.transicion_permitida),
/// porque las disparan varios servicios y la base es la única que las ve a todas.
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
