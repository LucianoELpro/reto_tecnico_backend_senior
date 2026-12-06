namespace BuildingBlocks.Messaging.RabbitMq.Publicacion;

/// <summary>Un mensaje listo para enviar: el cuerpo ya serializado y los datos del sobre como propiedades AMQP.</summary>
internal sealed record MensajeSaliente(
    string Exchange,
    string RoutingKey,
    Guid MessageId,
    string CorrelationId,
    string Tipo,
    DateTimeOffset OcurridoEn,
    ReadOnlyMemory<byte> Cuerpo,
    int Intentos = 0);
