using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using FluentValidation;

namespace BuildingBlocks.Application.Cqrs.Decorators;

internal sealed class ValidationQueryHandlerDecorator<TQuery, TResult>(
    IQueryHandler<TQuery, TResult> inner,
    IEnumerable<IValidator<TQuery>> validators)
    : IQueryHandler<TQuery, TResult>
    where TQuery : IQuery<TResult>
{
    public async Task<Result<TResult>> HandleAsync(TQuery query, CancellationToken cancellationToken)
    {
        var error = await RequestValidator.ValidateAsync(validators, query, cancellationToken).ConfigureAwait(false);
        return error is null
            ? await inner.HandleAsync(query, cancellationToken).ConfigureAwait(false)
            : error;
    }
}
