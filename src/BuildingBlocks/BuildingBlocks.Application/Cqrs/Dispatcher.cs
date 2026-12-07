using System.Collections.Concurrent;
using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Application.Cqrs;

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
            static (key, open) => Activator.CreateInstance(open.MakeGenericType(key.Request, key.Result))!, //aca busca el tipo en el contenedor de DI Lucho
            openInvokerType);

    private static THandler Resolve<THandler>(IServiceProvider serviceProvider, Type requestType)
        where THandler : notnull =>
        serviceProvider.GetService<THandler>()
        ?? throw new InvalidOperationException($"No hay handler registrado para {requestType.Name}.");

    private abstract class HandlerInvoker<TResult>
    {
        public abstract Task<Result<TResult>> InvokeAsync(object request, IServiceProvider serviceProvider, CancellationToken cancellationToken);
    }

    private sealed class CommandHandlerInvoker<TCommand, TResult> : HandlerInvoker<TResult>
        where TCommand : ICommand<TResult>
    {
        public override Task<Result<TResult>> InvokeAsync(object request, IServiceProvider serviceProvider, CancellationToken cancellationToken) =>
            Resolve<ICommandHandler<TCommand, TResult>>(serviceProvider, typeof(TCommand)) // aca resuelve y envia el command que corresponde Lucho
                .HandleAsync((TCommand)request, cancellationToken);  //llama al command dero
    }

    private sealed class QueryHandlerInvoker<TQuery, TResult> : HandlerInvoker<TResult>
        where TQuery : IQuery<TResult>
    {
        public override Task<Result<TResult>> InvokeAsync(object request, IServiceProvider serviceProvider, CancellationToken cancellationToken) =>
            Resolve<IQueryHandler<TQuery, TResult>>(serviceProvider, typeof(TQuery)) // aca resuelve y envia el command que corresponde Lucho
                .HandleAsync((TQuery)request, cancellationToken);
    }
}
