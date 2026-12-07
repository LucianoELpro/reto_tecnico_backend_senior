namespace BuildingBlocks.Application.Abstractions.Messaging;

public interface IMessageHandler<T>
{
    Task HandleAsync(MessageEnvelope<T> message, CancellationToken cancellationToken);
}
