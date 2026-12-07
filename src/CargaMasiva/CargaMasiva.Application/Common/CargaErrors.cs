using BuildingBlocks.Application.Results;

namespace CargaMasiva.Application.Common;

public static class CargaErrors
{
    public static readonly Error TransicionInvalida =
        Error.Conflict("carga.transicion_invalida", "La carga no puede pasar a ese estado desde el actual.");

    public static readonly Error CargaNoEncontrada =
        Error.NotFound("carga.no_encontrada", "La carga no existe.");
}
