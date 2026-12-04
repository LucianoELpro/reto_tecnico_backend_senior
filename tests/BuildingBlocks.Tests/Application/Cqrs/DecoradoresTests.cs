using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Cqrs;
using BuildingBlocks.Application.Cqrs.Decorators;
using BuildingBlocks.Application.DependencyInjection;
using BuildingBlocks.Application.Results;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace BuildingBlocks.Tests.Application.Cqrs;

public sealed class DecoradoresTests
{
    [Fact]
    public async Task ValidationDecorator_ComandoInvalido_DevuelveErrorSinLlamarAlHandler()
    {
        var handler = new CrearProductoHandler();
        var decorador = new ValidationCommandHandlerDecorator<CrearProductoCommand, long>(
            handler, [new CrearProductoValidator()]);

        var result = await decorador.HandleAsync(new CrearProductoCommand(""), TestContext.Current.CancellationToken);

        handler.Llamadas.ShouldBe(0);
        result.Error!.Type.ShouldBe(ErrorType.Validation);
        result.Error.Details!.ShouldContainKey(nameof(CrearProductoCommand.Nombre));
    }

    [Fact]
    public async Task ValidationDecorator_ComandoValido_LlamaAlHandler()
    {
        var handler = new CrearProductoHandler();
        var decorador = new ValidationCommandHandlerDecorator<CrearProductoCommand, long>(
            handler, [new CrearProductoValidator()]);

        var result = await decorador.HandleAsync(new CrearProductoCommand("Arroz"), TestContext.Current.CancellationToken);

        handler.Llamadas.ShouldBe(1);
        result.IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public async Task LoggingDecorator_DevuelveElMismoResultadoDelHandler()
    {
        var decorador = new LoggingCommandHandlerDecorator<CrearProductoCommand, long>(
            new CrearProductoHandler(),
            NullLogger<LoggingCommandHandlerDecorator<CrearProductoCommand, long>>.Instance,
            TimeProvider.System);

        var result = await decorador.HandleAsync(new CrearProductoCommand("Arroz"), TestContext.Current.CancellationToken);

        result.Value.ShouldBe(7);
    }

    [Fact]
    public async Task AddCqrs_RegistraHandlersValidadoresYDecoradores()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddCqrs(typeof(DecoradoresTests).Assembly);
        await using var sp = services.BuildServiceProvider();
        using var scope = sp.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

        var invalido = await dispatcher.SendAsync(new CrearProductoCommand(""), TestContext.Current.CancellationToken);
        var valido = await dispatcher.SendAsync(new CrearProductoCommand("Arroz"), TestContext.Current.CancellationToken);

        invalido.Error!.Type.ShouldBe(ErrorType.Validation);
        valido.Value.ShouldBe(7);
        scope.ServiceProvider.GetRequiredService<ICommandHandler<CrearProductoCommand, long>>()
            .ShouldBeOfType<LoggingCommandHandlerDecorator<CrearProductoCommand, long>>();
    }

    [Fact]
    public async Task AddCqrs_ConsultaInvalida_DevuelveErrorDeValidacion()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddCqrs(typeof(DecoradoresTests).Assembly);
        await using var sp = services.BuildServiceProvider();
        using var scope = sp.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

        var invalida = await dispatcher.QueryAsync(new BuscarProductosQuery(0), TestContext.Current.CancellationToken);
        var valida = await dispatcher.QueryAsync(new BuscarProductosQuery(2), TestContext.Current.CancellationToken);

        invalida.Error!.Details!.ShouldContainKey(nameof(BuscarProductosQuery.Pagina));
        valida.Value.ShouldBe(2);
    }
}

public sealed record CrearProductoCommand(string Nombre) : ICommand<long>;

public sealed class CrearProductoValidator : AbstractValidator<CrearProductoCommand>
{
    public CrearProductoValidator() => RuleFor(c => c.Nombre).NotEmpty();
}

public sealed class CrearProductoHandler : ICommandHandler<CrearProductoCommand, long>
{
    public int Llamadas { get; private set; }

    public Task<Result<long>> HandleAsync(CrearProductoCommand command, CancellationToken cancellationToken)
    {
        Llamadas++;
        return Task.FromResult(Result<long>.Success(7));
    }
}

public sealed record BuscarProductosQuery(int Pagina) : IQuery<int>;

public sealed class BuscarProductosValidator : AbstractValidator<BuscarProductosQuery>
{
    public BuscarProductosValidator() => RuleFor(q => q.Pagina).GreaterThan(0);
}

public sealed class BuscarProductosHandler : IQueryHandler<BuscarProductosQuery, int>
{
    public Task<Result<int>> HandleAsync(BuscarProductosQuery query, CancellationToken cancellationToken) =>
        Task.FromResult(Result<int>.Success(query.Pagina));
}
