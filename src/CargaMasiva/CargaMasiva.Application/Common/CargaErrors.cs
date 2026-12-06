using BuildingBlocks.Application.Results;

namespace CargaMasiva.Application.Common;

public static class CargaErrors
{
    /// <summary>La transición no aplica desde el estado actual (p. ej. el paso ya se hizo en un intento anterior).</summary>
    public static readonly Error TransicionInvalida =
        Error.Conflict("carga.transicion_invalida", "La carga no puede pasar a ese estado desde el actual.");

    /// <summary>Mismo error si no existe o es de otro usuario.</summary>
    public static readonly Error CargaNoEncontrada =
        Error.NotFound("carga.no_encontrada", "La carga no existe.");
}
