namespace BuildingBlocks.Messaging.RabbitMq.Outbox;

public sealed class OutboxPublisherOptions
{
    public const string Seccion = "Outbox";

    public TimeSpan Intervalo { get; init; } = TimeSpan.FromSeconds(1);

    public int Lote { get; init; } = 50;
}
