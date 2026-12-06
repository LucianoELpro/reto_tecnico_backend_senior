using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Notificaciones.Application.Abstractions;
using Notificaciones.Domain.Correos;
using Polly;
using Polly.Registry;

namespace Notificaciones.Infrastructure.Smtp;

/// <summary>
/// Envía con MailKit dentro de un pipeline de resiliencia: reintentos con espera exponencial,
/// circuit breaker y timeout. Si el SMTP sigue caído, la excepción sube y el mensaje vuelve a la cola de reintento.
/// </summary>
internal sealed class MailKitEnviador(IOptions<SmtpOptions> options, ResiliencePipelineProvider<string> pipelines) : IEnviadorCorreo
{
    public const string Pipeline = "smtp";

    public async Task EnviarAsync(Correo correo, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(correo);
        var o = options.Value;

        using var mensaje = new MimeMessage();
        mensaje.From.Add(MailboxAddress.Parse(o.Remitente));
        mensaje.To.Add(MailboxAddress.Parse(correo.Para));
        mensaje.Subject = correo.Asunto;
        mensaje.Body = new TextPart("html") { Text = correo.CuerpoHtml };

        await pipelines.GetPipeline(Pipeline).ExecuteAsync(
            async ct =>
            {
                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(o.Host, o.Puerto, o.UsarTls ? SecureSocketOptions.StartTls : SecureSocketOptions.None, ct)
                    .ConfigureAwait(false);
                if (!string.IsNullOrEmpty(o.Usuario))
                {
                    await smtp.AuthenticateAsync(o.Usuario, o.Password ?? string.Empty, ct).ConfigureAwait(false);
                }

                await smtp.SendAsync(mensaje, ct).ConfigureAwait(false);
                await smtp.DisconnectAsync(quit: true, ct).ConfigureAwait(false);
            },
            cancellationToken).ConfigureAwait(false);
    }
}
