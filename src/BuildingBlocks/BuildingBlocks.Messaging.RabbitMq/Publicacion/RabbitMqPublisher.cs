using System.Text.Json;
using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Messaging.RabbitMq.Conexion;
using RabbitMQ.Client;

namespace BuildingBlocks.Messaging.RabbitMq.Publicacion;

/// <summary>
/// Publica con confirmación: el await termina solo cuando RabbitMQ guardó el mensaje.
/// "mandatory": si ninguna cola lo recibiría, falla en vez de perderlo en silencio.
/// </summary>
internal sealed class RabbitMqPublisher(ConexionRabbitMq conexion) : IMessagePublisher, IAsyncDisposable
{
    public const string HeaderIntentos = "x-intentos";

    // Un canal no se puede usar desde dos hilos a la vez: se protege con un candado.
    private readonly SemaphoreSlim _candado = new(1, 1);
    private IChannel? _canal;

    public Task PublishAsync<T>(string routingKey, MessageEnvelope<T> message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        return PublicarAsync(
            new MensajeSaliente(
                Topologia.Exchange,
                routingKey,
                message.MessageId,
                message.CorrelationId,
                message.Type,
                message.OccurredAt,
                JsonSerializer.SerializeToUtf8Bytes(message.Payload, MessageJson.Options)),
            cancellationToken);
    }

    public async Task PublicarAsync(MensajeSaliente mensaje, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mensaje);
        await _candado.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var canal = await ObtenerCanalAsync(cancellationToken).ConfigureAwait(false);
            var propiedades = new BasicProperties
            {
                MessageId = mensaje.MessageId.ToString(),
                CorrelationId = mensaje.CorrelationId,
                Type = mensaje.Tipo,
                Timestamp = new AmqpTimestamp(mensaje.OcurridoEn.ToUnixTimeSeconds()),
                ContentType = "application/json",
                DeliveryMode = DeliveryModes.Persistent,
                Headers = new Dictionary<string, object?>(StringComparer.Ordinal) { [HeaderIntentos] = mensaje.Intentos },
            };

            await canal.BasicPublishAsync(
                mensaje.Exchange, mensaje.RoutingKey, mandatory: true, propiedades, mensaje.Cuerpo, cancellationToken)
                .ConfigureAwait(false);
        }
        finally
        {
            _candado.Release();
        }
    }

    private async Task<IChannel> ObtenerCanalAsync(CancellationToken cancellationToken)
    {
        if (_canal is { IsOpen: true })
        {
            return _canal;
        }

        var conexionAbierta = await conexion.ObtenerAsync(cancellationToken).ConfigureAwait(false);
        _canal = await conexionAbierta.CreateChannelAsync(
            new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true),
            cancellationToken).ConfigureAwait(false);
        return _canal;
    }

    public async ValueTask DisposeAsync()
    {
        if (_canal is not null)
        {
            await _canal.DisposeAsync().ConfigureAwait(false);
        }

        _candado.Dispose();
    }
}
