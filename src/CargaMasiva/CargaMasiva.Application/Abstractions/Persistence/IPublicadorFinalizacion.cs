using BuildingBlocks.Application.Abstractions.Messaging;
using CargaMasiva.Application.Common;

namespace CargaMasiva.Application.Abstractions.Persistence;

/// <summary>
/// Deja carga.finalizada en el outbox. Idempotente: el MessageId depende de la carga,
/// así que si el proceso se repite, el mensaje no se duplica.
/// </summary>
public interface IPublicadorFinalizacion
{
    Task PublicarAsync(MessageEnvelope<CargaFinalizadaMensaje> mensaje, CancellationToken cancellationToken);
}
