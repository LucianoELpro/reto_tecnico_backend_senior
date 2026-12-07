using BuildingBlocks.Application.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace Auth.Application.DependencyInjection;

public static class AuthApplicationExtensions
{
    public static IServiceCollection AddAuthApplication(this IServiceCollection services) =>
        services.AddCqrs(typeof(AuthApplicationExtensions).Assembly);
}
