using BuildingBlocks.Application.Abstractions.Messaging;
using CargaMasiva.Application.Common;

namespace CargaMasiva.Application.Abstractions.Persistence;

public interface IPublicadorFinalizacion
{
    Task PublicarAsync(MessageEnvelope<CargaFinalizadaMensaje> mensaje, CancellationToken cancellationToken);
}
