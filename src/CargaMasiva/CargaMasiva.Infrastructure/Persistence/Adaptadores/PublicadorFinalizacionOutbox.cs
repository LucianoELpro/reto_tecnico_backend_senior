using System.Text.Json;
using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Messaging;
using CargaMasiva.Application.Abstractions.Persistence;
using CargaMasiva.Application.Common;
using Dapper;
using Npgsql;

namespace CargaMasiva.Infrastructure.Persistence.Adaptadores;

/// <summary>
/// Escribe carga.finalizada en la tabla outbox de Carga Masiva. ON CONFLICT DO NOTHING:
/// si el procesamiento se repite, el MessageId (determinista) ya está y no se duplica el aviso.
/// </summary>
internal sealed class PublicadorFinalizacionOutbox(NpgsqlDataSource dataSource) : IPublicadorFinalizacion
{
    public async Task PublicarAsync(MessageEnvelope<CargaFinalizadaMensaje> mensaje, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mensaje);
        var conexion = await dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using (conexion.ConfigureAwait(false))
        {
            await conexion.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO carga.outbox (id, tipo, routing_key, payload, correlation_id, creado_en)
                VALUES (@id, @tipo, @routingKey, CAST(@payload AS jsonb), @correlationId, @creadoEn)
                ON CONFLICT (id) DO NOTHING
                """,
                new
                {
                    id = mensaje.MessageId,
                    tipo = mensaje.Type,
                    routingKey = CargaFinalizadaMensaje.RoutingKey,
                    payload = JsonSerializer.Serialize(mensaje.Payload, MessageJson.Options),
                    correlationId = mensaje.CorrelationId,
                    creadoEn = mensaje.OccurredAt,
                },
                cancellationToken: cancellationToken)).ConfigureAwait(false);
        }
    }
}
