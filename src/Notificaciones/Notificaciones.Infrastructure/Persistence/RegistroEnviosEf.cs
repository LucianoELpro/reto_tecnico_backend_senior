using Microsoft.EntityFrameworkCore;
using Notificaciones.Application.Abstractions;
using Notificaciones.Domain.Correos;
using Notificaciones.Infrastructure.Persistence.Tablas;

namespace Notificaciones.Infrastructure.Persistence;

internal sealed class RegistroEnviosEf(NotificacionesDbContext db, TimeProvider timeProvider) : IRegistroEnvios
{
    public Task<bool> YaEnviadoAsync(Guid messageId, CancellationToken cancellationToken) =>
        db.Enviadas.AnyAsync(n => n.MessageId == messageId, cancellationToken);

    public async Task RegistrarAsync(Guid messageId, long idCarga, Correo correo, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(correo);
        db.Enviadas.Add(new NotificacionEnviada
        {
            MessageId = messageId,
            IdCarga = idCarga,
            Para = correo.Para,
            Asunto = correo.Asunto.Length > 300 ? correo.Asunto[..300] : correo.Asunto,
            EnviadoEn = timeProvider.GetUtcNow(),
        });
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
