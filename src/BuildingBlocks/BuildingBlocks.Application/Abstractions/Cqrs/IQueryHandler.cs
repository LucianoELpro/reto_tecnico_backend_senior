using BuildingBlocks.Application.Results;

namespace BuildingBlocks.Application.Abstractions.Cqrs;

/// <summary>Un caso de uso de lectura. Una clase por consulta (SRP).</summary>
public interface IQueryHandler<in TQuery, TResult>
    where TQuery : IQuery<TResult>
{
    Task<Result<TResult>> HandleAsync(TQuery query, CancellationToken cancellationToken);
}
