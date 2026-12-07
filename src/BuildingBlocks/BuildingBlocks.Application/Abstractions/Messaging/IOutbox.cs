namespace BuildingBlocks.Application.Abstractions.Messaging;

public interface IOutbox
{
    void Agregar<T>(string routingKey, MessageEnvelope<T> message);
}
