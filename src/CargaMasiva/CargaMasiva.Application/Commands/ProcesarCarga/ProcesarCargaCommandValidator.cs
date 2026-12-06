using FluentValidation;

namespace CargaMasiva.Application.Commands.ProcesarCarga;

public sealed class ProcesarCargaCommandValidator : AbstractValidator<ProcesarCargaCommand>
{
    public ProcesarCargaCommandValidator()
    {
        RuleFor(c => c.IdCarga).GreaterThan(0);
        RuleFor(c => c.RutaArchivo).NotEmpty().MaximumLength(1024);
        RuleFor(c => c.Usuario).NotEmpty();
    }
}
