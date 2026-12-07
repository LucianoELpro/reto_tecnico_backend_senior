using BuildingBlocks.Application.Abstractions.Cqrs;
using Notificaciones.Application.Common;

namespace Notificaciones.Application.Commands.EnviarNotificacion;

public sealed record EnviarNotificacionCommand(Guid MessageId, CargaFinalizadaMensaje Mensaje) : ICommand<bool>;
