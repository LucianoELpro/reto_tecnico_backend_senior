using Auth.Application.Abstractions.Persistence;
using Auth.Application.Abstractions.Security;
using Auth.Application.DependencyInjection;
using Auth.Application.Commands.Login;
using Auth.Tests.Fakes;
using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Results;
using Microsoft.Extensions.DependencyInjection;

namespace Auth.Tests.Application;

public sealed class RegistroTests
{
    [Fact]
    public async Task AddAuthApplication_LoginInvalido_LoFrenaLaValidacion()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthApplication();
        services.AddSingleton<IUsuarioRepository, FakeUsuarioRepository>();
        services.AddSingleton<IRefreshTokenRepository, FakeRefreshTokenRepository>();
        services.AddSingleton<IPasswordVerifier, FakePasswordVerifier>();
        services.AddSingleton<ITokenGenerator>(new FakeTokenGenerator(TimeProvider.System));
        services.AddSingleton<IUnitOfWork, FakeUnitOfWork>();
        await using var sp = services.BuildServiceProvider();

        var dispatcher = sp.GetRequiredService<IDispatcher>();
        var result = await dispatcher.SendAsync(
            new LoginCommand("no-es-correo", ""), TestContext.Current.CancellationToken);

        result.Error!.Type.ShouldBe(ErrorType.Validation);
        result.Error.Details!.Keys.ShouldBe(
            [nameof(LoginCommand.Correo), nameof(LoginCommand.Password)], ignoreOrder: true);
    }
}
