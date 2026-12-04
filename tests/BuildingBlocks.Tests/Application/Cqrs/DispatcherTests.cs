using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Cqrs;
using BuildingBlocks.Application.Results;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Tests.Application.Cqrs;

public sealed class DispatcherTests
{
    [Fact]
    public async Task Dispatcher_SendAsync_EjecutaElHandlerDelComando()
    {
        var dispatcher = CrearDispatcher(s =>
            s.AddScoped<ICommandHandler<SumarCommand, int>, SumarHandler>());

        var result = await dispatcher.SendAsync(new SumarCommand(40, 2), TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(42);
    }

    [Fact]
    public async Task Dispatcher_QueryAsync_EjecutaElHandlerDeLaConsulta()
    {
        var dispatcher = CrearDispatcher(s =>
            s.AddScoped<IQueryHandler<SaludoQuery, string>, SaludoHandler>());

        var result = await dispatcher.QueryAsync(new SaludoQuery("Ana"), TestContext.Current.CancellationToken);

        result.Value.ShouldBe("Hola, Ana");
    }

    [Fact]
    public async Task Dispatcher_SinHandlerRegistrado_LanzaInvalidOperation()
    {
        var dispatcher = CrearDispatcher(_ => { });

        await Should.ThrowAsync<InvalidOperationException>(
            () => dispatcher.SendAsync(new SumarCommand(1, 1), TestContext.Current.CancellationToken));
    }

    private static IDispatcher CrearDispatcher(Action<IServiceCollection> registrar)
    {
        var services = new ServiceCollection();
        services.AddScoped<IDispatcher, Dispatcher>();
        registrar(services);
        return services.BuildServiceProvider().GetRequiredService<IDispatcher>();
    }

    private sealed record SumarCommand(int A, int B) : ICommand<int>;

    private sealed class SumarHandler : ICommandHandler<SumarCommand, int>
    {
        public Task<Result<int>> HandleAsync(SumarCommand command, CancellationToken cancellationToken) =>
            Task.FromResult(Result<int>.Success(command.A + command.B));
    }

    private sealed record SaludoQuery(string Nombre) : IQuery<string>;

    private sealed class SaludoHandler : IQueryHandler<SaludoQuery, string>
    {
        public Task<Result<string>> HandleAsync(SaludoQuery query, CancellationToken cancellationToken) =>
            Task.FromResult(Result<string>.Success($"Hola, {query.Nombre}"));
    }
}
