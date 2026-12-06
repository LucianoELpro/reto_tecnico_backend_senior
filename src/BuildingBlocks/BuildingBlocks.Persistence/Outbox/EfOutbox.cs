using BuildingBlocks.Application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Persistence.Outbox;

/// <summary>Agrega el mensaje al DbContext del servicio: se guarda con el mismo SaveChanges que los datos.</summary>
internal sealed class EfOutbox<TContext>(TContext context) : IOutbox
    where TContext : DbContext
{
    public void Agregar<T>(string routingKey, MessageEnvelope<T> message) =>
        context.Set<OutboxMensaje>().Add(OutboxMensaje.Desde(routingKey, message));
}
