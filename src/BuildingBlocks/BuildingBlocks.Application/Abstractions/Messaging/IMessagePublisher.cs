namespace BuildingBlocks.Application.Abstractions.Messaging;

/// <summary>Publica un mensaje en el broker. La implementación (RabbitMQ) vive en infraestructura.</summary>
public interface IMessagePublisher
{
    Task PublishAsync<T>(string routingKey, MessageEnvelope<T> message, CancellationToken cancellationToken);
}
