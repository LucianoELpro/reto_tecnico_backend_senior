using System.Text.Json;
using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Messaging.RabbitMq.Conexion;
using BuildingBlocks.Messaging.RabbitMq.Publicacion;
using BuildingBlocks.Persistence.Inbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace BuildingBlocks.Messaging.RabbitMq.Consumo;

/// <summary>
/// Consumidor genérico de una cola:
/// - Ack manual: el mensaje se confirma solo cuando el trabajo terminó. Si el proceso muere antes, RabbitMQ lo reentrega.
/// - Inbox: si el MessageId ya se procesó, se confirma sin repetir nada.
/// - Falla: se reenvía a {cola}.reintento (espera 10 s) con x-intentos + 1. Al agotar los intentos va a {cola}.dlq.
/// - prefetch 1: cada réplica toma un mensaje a la vez; con 3 réplicas se reparten el trabajo.
/// </summary>
internal sealed partial class RabbitMqConsumerService<T, TContext>(
    string cola,
    ConexionRabbitMq conexion,
    RabbitMqPublisher publisher,
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    IOptions<ConsumidorOptions> options,
    ILogger<RabbitMqConsumerService<T, TContext>> logger) : BackgroundService
    where TContext : DbContext
{
    private IChannel? _canal;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // RabbitMQ puede tardar en estar listo: se reintenta conectar hasta lograrlo.
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var conexionAbierta = await conexion.ObtenerAsync(stoppingToken).ConfigureAwait(false);
                _canal = await conexionAbierta.CreateChannelAsync(cancellationToken: stoppingToken).ConfigureAwait(false);
                await _canal.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, stoppingToken).ConfigureAwait(false);

                var consumidor = new AsyncEventingBasicConsumer(_canal);
                consumidor.ReceivedAsync += (_, entrega) => ProcesarEntregaAsync(entrega, stoppingToken);
                await _canal.BasicConsumeAsync(cola, autoAck: false, consumidor, stoppingToken).ConfigureAwait(false);
                LogEscuchando(logger, cola);
                return;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
#pragma warning disable CA1031 // Se reintenta la conexión; el servicio no debe morir.
            catch (Exception ex)
#pragma warning restore CA1031
            {
                LogSinConexion(logger, ex, cola);
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), timeProvider, stoppingToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }
        }
    }

    internal async Task ProcesarEntregaAsync(BasicDeliverEventArgs entrega, CancellationToken cancellationToken)
    {
        await ProcesarAsync(entrega.BasicProperties, entrega.Body, cancellationToken).ConfigureAwait(false);

        // Procesado, duplicado, reenviado a reintento o a la DLQ: en todos los casos este mensaje ya tiene destino.
        await _canal!.BasicAckAsync(entrega.DeliveryTag, multiple: false, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Procesa un mensaje y decide su destino. Devuelve qué pasó (para logs y pruebas).</summary>
    internal async Task<ResultadoConsumo> ProcesarAsync(
        IReadOnlyBasicProperties propiedades, ReadOnlyMemory<byte> cuerpo, CancellationToken cancellationToken)
    {
        var sobre = Leer(propiedades, cuerpo);
        using var _ = logger.BeginScope(new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["CorrelationId"] = propiedades.CorrelationId ?? string.Empty,
            ["MessageId"] = propiedades.MessageId ?? string.Empty,
        });

        if (sobre is null)
        {
            // Un mensaje ilegible no mejora reintentando: directo a la DLQ.
            LogIlegible(logger, cola);
            await ReenviarAsync(Topologia.ColaDlq(cola), propiedades, cuerpo, Intentos(propiedades), cancellationToken).ConfigureAwait(false);
            return ResultadoConsumo.Dlq;
        }

        try
        {
            var scope = scopeFactory.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                var db = scope.ServiceProvider.GetRequiredService<TContext>();
                if (await db.Set<InboxMensaje>().AnyAsync(m => m.MessageId == sobre.MessageId, cancellationToken).ConfigureAwait(false))
                {
                    LogDuplicado(logger, sobre.MessageId);
                    return ResultadoConsumo.Duplicado;
                }

                await scope.ServiceProvider.GetRequiredService<IMessageHandler<T>>()
                    .HandleAsync(sobre, cancellationToken).ConfigureAwait(false);

                db.Set<InboxMensaje>().Add(new InboxMensaje(sobre.MessageId, timeProvider.GetUtcNow()));
                await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                return ResultadoConsumo.Procesado;
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
#pragma warning disable CA1031 // Cualquier fallo del handler se gestiona con reintento o DLQ.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            var intentos = Intentos(propiedades) + 1;
            if (intentos < options.Value.MaximoIntentos)
            {
                LogReintento(logger, ex, cola, intentos, options.Value.MaximoIntentos);
                await ReenviarAsync(Topologia.ColaReintento(cola), propiedades, cuerpo, intentos, cancellationToken).ConfigureAwait(false);
                return ResultadoConsumo.Reintento;
            }

            LogAgotado(logger, ex, cola, intentos);
            await ReenviarAsync(Topologia.ColaDlq(cola), propiedades, cuerpo, intentos, cancellationToken).ConfigureAwait(false);
            await NotificarAgotadoAsync(sobre, ex, cancellationToken).ConfigureAwait(false);
            return ResultadoConsumo.Dlq;
        }
    }

    private async Task NotificarAgotadoAsync(MessageEnvelope<T> sobre, Exception error, CancellationToken cancellationToken)
    {
        try
        {
            var scope = scopeFactory.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                var manejador = scope.ServiceProvider.GetService<IMessageExhaustedHandler<T>>();
                if (manejador is not null)
                {
                    await manejador.HandleExhaustedAsync(sobre, error, cancellationToken).ConfigureAwait(false);
                }
            }
        }
#pragma warning disable CA1031 // El mensaje ya está a salvo en la DLQ; este paso es lo mejor que se puede hacer.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            LogFalloAgotado(logger, ex, cola);
        }
    }

    private Task ReenviarAsync(
        string colaDestino, IReadOnlyBasicProperties propiedades, ReadOnlyMemory<byte> cuerpo, int intentos, CancellationToken cancellationToken) =>
        // Exchange por defecto (""): la routing key es el nombre exacto de la cola destino.
        publisher.PublicarAsync(
            new MensajeSaliente(
                string.Empty,
                colaDestino,
                Guid.TryParse(propiedades.MessageId, out var id) ? id : Guid.Empty,
                propiedades.CorrelationId ?? string.Empty,
                propiedades.Type ?? string.Empty,
                DateTimeOffset.FromUnixTimeSeconds(propiedades.Timestamp.UnixTime),
                cuerpo.ToArray(),
                intentos),
            cancellationToken);

    private static MessageEnvelope<T>? Leer(IReadOnlyBasicProperties propiedades, ReadOnlyMemory<byte> cuerpo)
    {
        if (!Guid.TryParse(propiedades.MessageId, out var messageId))
        {
            return null;
        }

        try
        {
            var payload = JsonSerializer.Deserialize<T>(cuerpo.Span, MessageJson.Options);
            return payload is null
                ? null
                : new MessageEnvelope<T>(
                    messageId,
                    propiedades.CorrelationId ?? string.Empty,
                    propiedades.Type ?? string.Empty,
                    DateTimeOffset.FromUnixTimeSeconds(propiedades.Timestamp.UnixTime),
                    payload);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static int Intentos(IReadOnlyBasicProperties propiedades) =>
        propiedades.Headers is not null
        && propiedades.Headers.TryGetValue(RabbitMqPublisher.HeaderIntentos, out var valor)
        && valor is int n
            ? n
            : 0;

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken).ConfigureAwait(false);
        if (_canal is not null)
        {
            await _canal.DisposeAsync().ConfigureAwait(false);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Escuchando la cola {Cola}")]
    private static partial void LogEscuchando(ILogger logger, string cola);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Sin conexión con RabbitMQ para la cola {Cola}; se reintenta en 5 s")]
    private static partial void LogSinConexion(ILogger logger, Exception ex, string cola);

    [LoggerMessage(Level = LogLevel.Error, Message = "Mensaje ilegible en {Cola}: va directo a la DLQ")]
    private static partial void LogIlegible(ILogger logger, string cola);

    [LoggerMessage(Level = LogLevel.Information, Message = "Mensaje {MessageId} ya procesado: se descarta")]
    private static partial void LogDuplicado(ILogger logger, Guid messageId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Falló el mensaje de {Cola} (intento {Intento} de {Maximo}); se reintenta en 10 s")]
    private static partial void LogReintento(ILogger logger, Exception ex, string cola, int intento, int maximo);

    [LoggerMessage(Level = LogLevel.Error, Message = "Mensaje de {Cola} agotó sus {Intentos} intentos: va a la DLQ")]
    private static partial void LogAgotado(ILogger logger, Exception ex, string cola, int intentos);

    [LoggerMessage(Level = LogLevel.Error, Message = "No se pudo ejecutar el manejo de mensaje agotado de {Cola}")]
    private static partial void LogFalloAgotado(ILogger logger, Exception ex, string cola);
}

internal enum ResultadoConsumo
{
    Procesado,
    Duplicado,
    Reintento,
    Dlq,
}
