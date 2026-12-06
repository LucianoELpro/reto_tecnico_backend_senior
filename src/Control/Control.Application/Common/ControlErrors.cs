using BuildingBlocks.Application.Results;

namespace Control.Application.Common;

public static class ControlErrors
{
    public static readonly Error AlmacenamientoNoDisponible =
        Error.Unavailable("control.almacenamiento_no_disponible", "No se pudo guardar el archivo. Intenta de nuevo en unos minutos.");

    /// <summary>Mismo error si no existe o si es de otro usuario: no se revela qué cargas existen.</summary>
    public static readonly Error CargaNoEncontrada =
        Error.NotFound("control.carga_no_encontrada", "La carga no existe.");

    public static readonly Error TransicionInvalida =
        Error.Conflict("control.transicion_invalida", "La carga no puede pasar a ese estado desde el actual.");
}
