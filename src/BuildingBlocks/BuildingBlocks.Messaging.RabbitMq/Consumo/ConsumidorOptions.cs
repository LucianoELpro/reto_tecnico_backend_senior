namespace BuildingBlocks.Messaging.RabbitMq.Consumo;

public sealed class ConsumidorOptions
{
    public const string Seccion = "Consumidor";

    /// <summary>Intentos totales antes de mandar el mensaje a la DLQ.</summary>
    public int MaximoIntentos { get; init; } = 3;
}
