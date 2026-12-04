namespace BuildingBlocks.Application.Abstractions.Messaging;

/// <summary>
/// Sobre común de todo mensaje entre servicios. <paramref name="MessageId"/> permite descartar
/// duplicados (inbox) y <paramref name="CorrelationId"/> une los logs de toda la cadena.
/// </summary>
public sealed record MessageEnvelope<T>(
    Guid MessageId,
    string CorrelationId,
    string Type,
    DateTimeOffset OccurredAt,
    T Payload);
