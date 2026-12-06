using BuildingBlocks.Application.Abstractions.Cqrs;
using Notificaciones.Application.Common;

namespace Notificaciones.Application.Commands.EnviarNotificacion;

/// <param name="MessageId">Id del mensaje carga.finalizada: evita enviar dos veces el mismo correo.</param>
/// <returns>true si se envió el correo; false si ya se había enviado antes.</returns>
public sealed record EnviarNotificacionCommand(Guid MessageId, CargaFinalizadaMensaje Mensaje) : ICommand<bool>;
