using BuildingBlocks.Application.Results;

namespace BuildingBlocks.Application.Abstractions.Cqrs;

/// <summary>Punto único por el que los endpoints envían comandos y consultas a su handler.</summary>
public interface IDispatcher
{
    Task<Result<TResult>> SendAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken);

    Task<Result<TResult>> QueryAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken);
}
