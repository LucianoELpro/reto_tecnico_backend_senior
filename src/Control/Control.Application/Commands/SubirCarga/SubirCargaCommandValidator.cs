using Control.Application.Common;
using Control.Domain.Cargas;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace Control.Application.Commands.SubirCarga;

public sealed class SubirCargaCommandValidator : AbstractValidator<SubirCargaCommand>
{
    public SubirCargaCommandValidator(IOptions<OpcionesCarga> opciones)
    {
        ArgumentNullException.ThrowIfNull(opciones);
        var maximo = opciones.Value.TamanoMaximoBytes;

        RuleFor(c => c.Usuario).NotEmpty();

        RuleFor(c => c.NombreArchivo)
            .NotEmpty()
            .MaximumLength(CargaArchivo.LargoMaximoNombre)
            .Must(n => n.Trim().EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Solo se aceptan archivos Excel (.xlsx).");

        RuleFor(c => c.TamanoBytes)
            .GreaterThan(0).WithMessage("El archivo está vacío.")
            .LessThanOrEqualTo(maximo).WithMessage($"El archivo supera el máximo de {maximo / 1_048_576} MB.");

        // Solo si lo anterior pasó: no tiene sentido leer la firma de un archivo vacío o enorme.
        RuleFor(c => c.Contenido)
            .NotNull()
            .Must(FirmaArchivo.EsZip).WithMessage("El archivo no es un Excel válido.")
            .When(c => c.TamanoBytes is > 0 && c.TamanoBytes <= maximo);
    }
}
