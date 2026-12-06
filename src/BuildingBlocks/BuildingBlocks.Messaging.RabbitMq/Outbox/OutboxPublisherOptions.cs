namespace BuildingBlocks.Messaging.RabbitMq.Outbox;

public sealed class OutboxPublisherOptions
{
    public const string Seccion = "Outbox";

    /// <summary>Cada cuánto se revisa la tabla outbox.</summary>
    public TimeSpan Intervalo { get; init; } = TimeSpan.FromSeconds(1);

    /// <summary>Cuántos mensajes se publican por vuelta.</summary>
    public int Lote { get; init; } = 50;
}
