using System.Text.Json;
using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Messaging;

namespace BuildingBlocks.Persistence.Outbox;

/// <summary>Fila de la tabla outbox: un mensaje pendiente de publicar (PublicadoEn nulo) o ya publicado.</summary>
public sealed class OutboxMensaje
{
    private OutboxMensaje(Guid id, string tipo, string routingKey, string payload, string correlationId, DateTimeOffset creadoEn)
    {
        Id = id;
        Tipo = tipo;
        RoutingKey = routingKey;
        Payload = payload;
        CorrelationId = correlationId;
        CreadoEn = creadoEn;
    }

    /// <summary>Es el MessageId: el consumidor lo usa para descartar duplicados.</summary>
    public Guid Id { get; private set; }

    public string Tipo { get; private set; }

    public string RoutingKey { get; private set; }

    /// <summary>Cuerpo del mensaje ya serializado (solo el payload, en camelCase).</summary>
    public string Payload { get; private set; }

    public string CorrelationId { get; private set; }

    public DateTimeOffset CreadoEn { get; private set; }

    public DateTimeOffset? PublicadoEn { get; private set; }

    public static OutboxMensaje Desde<T>(string routingKey, MessageEnvelope<T> message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(routingKey);
        ArgumentNullException.ThrowIfNull(message);

        return new OutboxMensaje(
            message.MessageId,
            message.Type,
            routingKey,
            JsonSerializer.Serialize(message.Payload, MessageJson.Options),
            message.CorrelationId,
            message.OccurredAt);
    }

    public void MarcarPublicado(DateTimeOffset ahora) => PublicadoEn = ahora;
}
