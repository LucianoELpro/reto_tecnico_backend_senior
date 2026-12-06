namespace BuildingBlocks.Application.Abstractions.Messaging;

/// <summary>
/// Opcional: qué hacer cuando un mensaje agotó sus reintentos y se va a la DLQ
/// (p. ej. dejar la carga en Fallida para que el usuario no la vea "en proceso" para siempre).
/// </summary>
public interface IMessageExhaustedHandler<T>
{
    Task HandleExhaustedAsync(MessageEnvelope<T> message, Exception error, CancellationToken cancellationToken);
}
