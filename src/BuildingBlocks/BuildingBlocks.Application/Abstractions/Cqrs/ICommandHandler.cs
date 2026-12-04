using BuildingBlocks.Application.Results;

namespace BuildingBlocks.Application.Abstractions.Cqrs;

/// <summary>Un caso de uso de escritura. Una clase por comando (SRP).</summary>
public interface ICommandHandler<in TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
