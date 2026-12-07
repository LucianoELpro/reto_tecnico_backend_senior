using Notificaciones.Application.Common;
using Notificaciones.Domain.Correos;

namespace Notificaciones.Application.Plantillas;

public interface IPlantillaCorreo
{
    bool Aplica(string resultado);

    Correo Construir(CargaFinalizadaMensaje mensaje);
}
