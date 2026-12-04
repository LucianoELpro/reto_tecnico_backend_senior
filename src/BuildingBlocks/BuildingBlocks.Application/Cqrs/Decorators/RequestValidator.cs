using BuildingBlocks.Application.Results;
using FluentValidation;
using FluentValidation.Results;

namespace BuildingBlocks.Application.Cqrs.Decorators;

/// <summary>Lógica de validación compartida por los decoradores de comandos y de consultas.</summary>
internal static class RequestValidator
{
    /// <summary>Corre todos los validadores. Devuelve null si el request es válido.</summary>
    public static async Task<Error?> ValidateAsync<TRequest>(
        IEnumerable<IValidator<TRequest>> validators,
        TRequest request,
        CancellationToken cancellationToken)
    {
        var failures = new List<ValidationFailure>();
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(request, cancellationToken).ConfigureAwait(false);
            failures.AddRange(result.Errors);
        }

        if (failures.Count == 0)
        {
            return null;
        }

        var details = failures
            .GroupBy(f => f.PropertyName, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray(), StringComparer.Ordinal);

        return Error.Validation("validation", "Uno o más campos no son válidos.", details);
    }
}
