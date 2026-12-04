using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using FluentValidation;

namespace BuildingBlocks.Application.Cqrs.Decorators;

/// <summary>Valida el comando antes de que llegue al handler; si es inválido, corta aquí (OCP).</summary>
internal sealed class ValidationCommandHandlerDecorator<TCommand, TResult>(
    ICommandHandler<TCommand, TResult> inner,
    IEnumerable<IValidator<TCommand>> validators)
    : ICommandHandler<TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    public async Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        var error = await RequestValidator.ValidateAsync(validators, command, cancellationToken).ConfigureAwait(false);
        return error is null
            ? await inner.HandleAsync(command, cancellationToken).ConfigureAwait(false)
            : error;
    }
}
