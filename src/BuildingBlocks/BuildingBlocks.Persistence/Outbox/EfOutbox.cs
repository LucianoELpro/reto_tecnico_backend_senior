using BuildingBlocks.Application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Persistence.Outbox;

internal sealed class EfOutbox<TContext>(TContext context) : IOutbox
    where TContext : DbContext
{
    public void Agregar<T>(string routingKey, MessageEnvelope<T> message) =>
        context.Set<OutboxMensaje>().Add(OutboxMensaje.Desde(routingKey, message));
}
