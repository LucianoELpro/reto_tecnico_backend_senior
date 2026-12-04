using System.Collections.Concurrent;
using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Application.Cqrs;

/// <summary>
/// Busca en el contenedor el handler del tipo concreto del mensaje y lo ejecuta.
/// El endpoint solo conoce <see cref="ICommand{TResult}"/>; el tipo real (p. ej. LoginCommand)
/// se conoce en tiempo de ejecución, así que se cierra el genérico una vez por tipo y se cachea.
/// </summary>
internal sealed class Dispatcher(IServiceProvider serviceProvider) : IDispatcher
{
    private static readonly ConcurrentDictionary<(Type Request, Type Result), object> Invokers = new();

    public Task<Result<TResult>> SendAsync<TResult>(ICommand<TResult> command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return GetInvoker<TResult>(command.GetType(), typeof(CommandHandlerInvoker<,>))
            .InvokeAsync(command, serviceProvider, cancellationToken);
    }

    public Task<Result<TResult>> QueryAsync<TResult>(IQuery<TResult> query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        return GetInvoker<TResult>(query.GetType(), typeof(QueryHandlerInvoker<,>))
            .InvokeAsync(query, serviceProvider, cancellationToken);
    }

    private static HandlerInvoker<TResult> GetInvoker<TResult>(Type requestType, Type openInvokerType) =>
        (HandlerInvoker<TResult>)Invokers.GetOrAdd(
            (requestType, typeof(TResult)),
            static (key, open) => Activator.CreateInstance(open.MakeGenericType(key.Request, key.Result))!,
            openInvokerType);

    private static THandler Resolve<THandler>(IServiceProvider serviceProvider, Type requestType)
        where THandler : notnull =>
        serviceProvider.GetService<THandler>()
        ?? throw new InvalidOperationException($"No hay handler registrado para {requestType.Name}.");

    /// <summary>Puente sin el tipo concreto: permite invocar desde código que solo conoce TResult.</summary>
    private abstract class HandlerInvoker<TResult>
    {
        public abstract Task<Result<TResult>> InvokeAsync(object request, IServiceProvider serviceProvider, CancellationToken cancellationToken);
    }

    private sealed class CommandHandlerInvoker<TCommand, TResult> : HandlerInvoker<TResult>
        where TCommand : ICommand<TResult>
    {
        public override Task<Result<TResult>> InvokeAsync(object request, IServiceProvider serviceProvider, CancellationToken cancellationToken) =>
            Resolve<ICommandHandler<TCommand, TResult>>(serviceProvider, typeof(TCommand))
                .HandleAsync((TCommand)request, cancellationToken);
    }

    private sealed class QueryHandlerInvoker<TQuery, TResult> : HandlerInvoker<TResult>
        where TQuery : IQuery<TResult>
    {
        public override Task<Result<TResult>> InvokeAsync(object request, IServiceProvider serviceProvider, CancellationToken cancellationToken) =>
            Resolve<IQueryHandler<TQuery, TResult>>(serviceProvider, typeof(TQuery))
                .HandleAsync((TQuery)request, cancellationToken);
    }
}
