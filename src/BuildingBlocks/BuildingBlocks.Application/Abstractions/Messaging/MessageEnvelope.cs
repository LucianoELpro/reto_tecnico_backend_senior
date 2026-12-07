namespace BuildingBlocks.Application.Abstractions.Messaging;

public sealed record MessageEnvelope<T>(
    Guid MessageId,
    string CorrelationId,
    string Type,
    DateTimeOffset OccurredAt,
    T Payload);
