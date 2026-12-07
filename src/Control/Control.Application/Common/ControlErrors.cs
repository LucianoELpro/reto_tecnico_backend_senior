using BuildingBlocks.Application.Results;

namespace Control.Application.Common;

public static class ControlErrors
{
    public static readonly Error AlmacenamientoNoDisponible =
        Error.Unavailable("control.almacenamiento_no_disponible", "No se pudo guardar el archivo. Intenta de nuevo en unos minutos.");

    public static readonly Error CargaNoEncontrada =
        Error.NotFound("control.carga_no_encontrada", "La carga no existe.");

    public static readonly Error TransicionInvalida =
        Error.Conflict("control.transicion_invalida", "La carga no puede pasar a ese estado desde el actual.");
}
