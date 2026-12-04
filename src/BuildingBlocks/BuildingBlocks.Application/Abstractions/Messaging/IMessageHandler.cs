namespace BuildingBlocks.Application.Abstractions.Messaging;

/// <summary>Procesa un mensaje recibido de una cola.</summary>
public interface IMessageHandler<T>
{
    Task HandleAsync(MessageEnvelope<T> message, CancellationToken cancellationToken);
}
