using RabbitMQ.Client;

namespace BuildingBlocks.Messaging.RabbitMq.Conexion;

/// <summary>
/// Exchange, colas y enlaces del sistema. Declararlos es idempotente: cada servicio los declara al conectarse
/// y así nadie publica a una cola que aún no existe.
///
/// Por cada cola de trabajo hay dos más:
///   {cola}.reintento → espera 10 s (TTL) y devuelve el mensaje a {cola}.
///   {cola}.dlq       → mensajes que agotaron los reintentos; se revisan a mano.
/// </summary>
public static class Topologia
{
    public const string Exchange = "cargas.topic";

    public const string ColaCargaMasiva = "carga_masiva";

    public const string ColaNotificaciones = "notificaciones";

    public static readonly TimeSpan EsperaReintento = TimeSpan.FromSeconds(10);

    private static readonly (string Cola, string RoutingKey)[] ColasDeTrabajo =
    [
        (ColaCargaMasiva, "carga.registrada"),
        (ColaNotificaciones, "carga.finalizada"),
    ];

    public static string ColaReintento(string cola) => $"{cola}.reintento";

    public static string ColaDlq(string cola) => $"{cola}.dlq";

    internal static async Task DeclararAsync(IChannel canal, CancellationToken cancellationToken)
    {
        await canal.ExchangeDeclareAsync(Exchange, ExchangeType.Topic, durable: true, autoDelete: false, cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        foreach (var (cola, routingKey) in ColasDeTrabajo)
        {
            await canal.QueueDeclareAsync(cola, durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken)
                .ConfigureAwait(false);
            await canal.QueueBindAsync(cola, Exchange, routingKey, cancellationToken: cancellationToken).ConfigureAwait(false);

            // Cola de espera: nadie la consume. Al vencer el TTL, RabbitMQ manda el mensaje de vuelta a la cola principal.
            await canal.QueueDeclareAsync(
                ColaReintento(cola), durable: true, exclusive: false, autoDelete: false,
                arguments: new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["x-message-ttl"] = (int)EsperaReintento.TotalMilliseconds,
                    ["x-dead-letter-exchange"] = string.Empty,
                    ["x-dead-letter-routing-key"] = cola,
                },
                cancellationToken: cancellationToken).ConfigureAwait(false);

            await canal.QueueDeclareAsync(ColaDlq(cola), durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }
    }
}
