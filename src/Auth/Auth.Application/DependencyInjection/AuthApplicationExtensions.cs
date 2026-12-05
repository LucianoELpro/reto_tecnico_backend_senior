using BuildingBlocks.Application.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace Auth.Application.DependencyInjection;

public static class AuthApplicationExtensions
{
    /// <summary>Handlers y validadores de Auth. Los puertos los registra Auth.Infrastructure (tarea 1.3).</summary>
    public static IServiceCollection AddAuthApplication(this IServiceCollection services) =>
        services.AddCqrs(typeof(AuthApplicationExtensions).Assembly);
}
