namespace BuildingBlocks.Application.Abstractions.Messaging;

public interface IMessageExhaustedHandler<T>
{
    Task HandleExhaustedAsync(MessageEnvelope<T> message, Exception error, CancellationToken cancellationToken);
}
