using FluentValidation;

namespace Notificaciones.Application.Commands.EnviarNotificacion;

public sealed class EnviarNotificacionCommandValidator : AbstractValidator<EnviarNotificacionCommand>
{
    public EnviarNotificacionCommandValidator()
    {
        RuleFor(c => c.MessageId).NotEmpty();
        RuleFor(c => c.Mensaje).NotNull().DependentRules(() =>
        {
            RuleFor(c => c.Mensaje.IdCarga).GreaterThan(0);
            RuleFor(c => c.Mensaje.Usuario).NotEmpty().EmailAddress();
            RuleFor(c => c.Mensaje.Resultado).NotEmpty();
        });
    }
}
