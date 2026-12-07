using BuildingBlocks.Application.Results;

namespace BuildingBlocks.Application.Abstractions.Cqrs;

public interface ICommandHandler<in TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
