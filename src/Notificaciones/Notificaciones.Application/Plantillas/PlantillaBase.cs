using System.Globalization;
using System.Net;
using Notificaciones.Application.Common;
using Notificaciones.Domain.Correos;

namespace Notificaciones.Application.Plantillas;

/// <summary>Estructura común del correo. Cada plantilla define resultado, asunto, color y mensaje.</summary>
public abstract class PlantillaBase : IPlantillaCorreo
{
    protected abstract string Resultado { get; }

    protected abstract string Color { get; }

    public bool Aplica(string resultado) => string.Equals(resultado, Resultado, StringComparison.OrdinalIgnoreCase);

    public Correo Construir(CargaFinalizadaMensaje mensaje)
    {
        ArgumentNullException.ThrowIfNull(mensaje);
        var id = mensaje.IdCarga.ToString(CultureInfo.InvariantCulture);
        var fecha = mensaje.FechaFin.ToString("dd/MM/yyyy HH:mm 'UTC'", CultureInfo.InvariantCulture);

        // Todo lo que viene del mensaje se codifica: un detalle con "<script>" no se convierte en HTML.
        var cuerpo = $"""
            <div style="font-family:Segoe UI,Arial,sans-serif;max-width:560px">
              <h2 style="color:{Color};margin:0 0 12px">{WebUtility.HtmlEncode(Asunto(id))}</h2>
              <p>{WebUtility.HtmlEncode(Mensaje())}</p>
              <table style="border-collapse:collapse">
                <tr><td style="padding:4px 12px 4px 0;color:#555">Carga</td><td><strong>#{id}</strong></td></tr>
                <tr><td style="padding:4px 12px 4px 0;color:#555">Resultado</td><td>{WebUtility.HtmlEncode(Resultado)}</td></tr>
                <tr><td style="padding:4px 12px 4px 0;color:#555">Fecha</td><td>{fecha}</td></tr>
                <tr><td style="padding:4px 12px 4px 0;color:#555">Detalle</td><td>{WebUtility.HtmlEncode(mensaje.Detalle ?? "-")}</td></tr>
              </table>
            </div>
            """;

        return Correo.Crear(mensaje.Usuario, Asunto(id), cuerpo);
    }

    protected abstract string Asunto(string idCarga);

    protected abstract string Mensaje();
}
