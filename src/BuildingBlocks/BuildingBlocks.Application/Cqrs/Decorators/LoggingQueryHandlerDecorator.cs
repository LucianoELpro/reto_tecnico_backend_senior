using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Application.Cqrs.Decorators;

/// <summary>Registra nombre de la consulta, duración y si terminó bien o con qué error.</summary>
internal sealed class LoggingQueryHandlerDecorator<TQuery, TResult>(
    IQueryHandler<TQuery, TResult> inner,
    ILogger<LoggingQueryHandlerDecorator<TQuery, TResult>> logger,
    TimeProvider timeProvider)
    : IQueryHandler<TQuery, TResult>
    where TQuery : IQuery<TResult>
{
    public async Task<Result<TResult>> HandleAsync(TQuery query, CancellationToken cancellationToken)
    {
        var start = timeProvider.GetTimestamp();
        var result = await inner.HandleAsync(query, cancellationToken).ConfigureAwait(false);
        RequestLog.Write(logger, typeof(TQuery).Name, timeProvider.GetElapsedTime(start).TotalMilliseconds, result);
        return result;
    }
}
