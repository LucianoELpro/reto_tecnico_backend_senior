namespace BuildingBlocks.Messaging.RabbitMq.Publicacion;

internal sealed record MensajeSaliente(
    string Exchange,
    string RoutingKey,
    Guid MessageId,
    string CorrelationId,
    string Tipo,
    DateTimeOffset OcurridoEn,
    ReadOnlyMemory<byte> Cuerpo,
    int Intentos = 0);
