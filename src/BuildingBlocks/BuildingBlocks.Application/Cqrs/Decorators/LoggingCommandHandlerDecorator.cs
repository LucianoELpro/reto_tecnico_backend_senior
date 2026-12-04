using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Application.Cqrs.Decorators;

/// <summary>Registra nombre del comando, duración y si terminó bien o con qué error.</summary>
internal sealed class LoggingCommandHandlerDecorator<TCommand, TResult>(
    ICommandHandler<TCommand, TResult> inner,
    ILogger<LoggingCommandHandlerDecorator<TCommand, TResult>> logger,
    TimeProvider timeProvider)
    : ICommandHandler<TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    public async Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        var start = timeProvider.GetTimestamp();
        var result = await inner.HandleAsync(command, cancellationToken).ConfigureAwait(false);
        RequestLog.Write(logger, typeof(TCommand).Name, timeProvider.GetElapsedTime(start).TotalMilliseconds, result);
        return result;
    }
}
