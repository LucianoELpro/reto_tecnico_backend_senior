namespace BuildingBlocks.Application.Abstractions.Messaging;

/// <summary>
/// Bandeja de salida: el mensaje se guarda en la MISMA transacción que los datos del caso de uso.
/// Un proceso aparte lo publica después en el broker. Así nunca queda un dato sin su mensaje ni al revés.
/// </summary>
public interface IOutbox
{
    void Agregar<T>(string routingKey, MessageEnvelope<T> message);
}
