using System.Text;
using BuildingBlocks.Messaging.RabbitMq.Conexion;
using BuildingBlocks.Messaging.RabbitMq.Publicacion;
using BuildingBlocks.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BuildingBlocks.Messaging.RabbitMq.Outbox;

/// <summary>
/// El "mensajero" del outbox: cada segundo toma los mensajes pendientes, los publica y los marca publicados.
/// FOR UPDATE SKIP LOCKED: con varias réplicas, cada una toma filas distintas y nadie publica dos veces el mismo lote.
/// Si RabbitMQ está caído, los mensajes esperan en la tabla: no se pierde nada.
/// </summary>
internal sealed partial class OutboxPublisherService<TContext>(
    IServiceScopeFactory scopeFactory,
    RabbitMqPublisher publisher,
    TimeProvider timeProvider,
    IOptions<OutboxPublisherOptions> options,
    ILogger<OutboxPublisherService<TContext>> logger) : BackgroundService
    where TContext : DbContext
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var publicados = await PublicarPendientesAsync(stoppingToken).ConfigureAwait(false);
                if (publicados > 0)
                {
                    continue;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
#pragma warning disable CA1031 // El servicio no debe morir: registra el fallo y reintenta en la próxima vuelta.
            catch (Exception ex)
#pragma warning restore CA1031
            {
                LogFallo(logger, ex);
            }

            try
            {
                await Task.Delay(options.Value.Intervalo, timeProvider, stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    internal async Task<int> PublicarPendientesAsync(CancellationToken cancellationToken)
    {
        var scope = scopeFactory.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var db = scope.ServiceProvider.GetRequiredService<TContext>();
            var esquema = db.Model.GetDefaultSchema();
            var tabla = esquema is null ? "outbox" : $"\"{esquema}\".outbox";

            var transaccion = await db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            await using (transaccion.ConfigureAwait(false))
            {
#pragma warning disable EF1002 // El nombre de la tabla sale del modelo, no de datos externos.
                var pendientes = await db.Set<OutboxMensaje>()
                    .FromSqlRaw(
                        $"SELECT * FROM {tabla} WHERE publicado_en IS NULL ORDER BY creado_en LIMIT {options.Value.Lote} FOR UPDATE SKIP LOCKED")
                    .ToListAsync(cancellationToken).ConfigureAwait(false);
#pragma warning restore EF1002

                foreach (var mensaje in pendientes)
                {
                    await publisher.PublicarAsync(
                        new MensajeSaliente(
                            Topologia.Exchange,
                            mensaje.RoutingKey,
                            mensaje.Id,
                            mensaje.CorrelationId,
                            mensaje.Tipo,
                            mensaje.CreadoEn,
                            Encoding.UTF8.GetBytes(mensaje.Payload)),
                        cancellationToken).ConfigureAwait(false);

                    // Si el proceso muere justo aquí, el mensaje se publicará otra vez: por eso los consumidores tienen inbox.
                    mensaje.MarcarPublicado(timeProvider.GetUtcNow());
                    LogPublicado(logger, mensaje.RoutingKey, mensaje.Id, mensaje.CorrelationId);
                }

                await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                await transaccion.CommitAsync(cancellationToken).ConfigureAwait(false);
                return pendientes.Count;
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Outbox: publicado {RoutingKey} {MessageId} (correlación {CorrelationId})")]
    private static partial void LogPublicado(ILogger logger, string routingKey, Guid messageId, string correlationId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Outbox: no se pudo publicar; se reintenta en la próxima vuelta")]
    private static partial void LogFallo(ILogger logger, Exception ex);
}
