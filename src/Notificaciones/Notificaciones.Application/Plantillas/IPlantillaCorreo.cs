using Notificaciones.Application.Common;
using Notificaciones.Domain.Correos;

namespace Notificaciones.Application.Plantillas;

/// <summary>
/// Una plantilla por resultado (patrón Estrategia). Un resultado nuevo es una clase nueva,
/// sin tocar las demás ni el handler (abierto/cerrado).
/// </summary>
public interface IPlantillaCorreo
{
    bool Aplica(string resultado);

    Correo Construir(CargaFinalizadaMensaje mensaje);
}
