namespace BuildingBlocks.Application.Abstractions.Messaging;

public interface IMessagePublisher
{
    Task PublishAsync<T>(string routingKey, MessageEnvelope<T> message, CancellationToken cancellationToken);
}
