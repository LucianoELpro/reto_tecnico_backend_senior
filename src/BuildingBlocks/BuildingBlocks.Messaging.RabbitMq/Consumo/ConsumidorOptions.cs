namespace BuildingBlocks.Messaging.RabbitMq.Consumo;

public sealed class ConsumidorOptions
{
    public const string Seccion = "Consumidor";

    public int MaximoIntentos { get; init; } = 3;
}
