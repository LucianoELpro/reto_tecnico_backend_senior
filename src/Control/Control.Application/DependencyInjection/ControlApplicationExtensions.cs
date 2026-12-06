using BuildingBlocks.Application.DependencyInjection;
using Control.Application.Common;
using Microsoft.Extensions.DependencyInjection;

namespace Control.Application.DependencyInjection;

public static class ControlApplicationExtensions
{
    /// <summary>Handlers y validadores de Control. Los puertos los registra Control.Infrastructure.</summary>
    public static IServiceCollection AddControlApplication(this IServiceCollection services)
    {
        services.AddOptions<OpcionesCarga>();
        return services.AddCqrs(typeof(ControlApplicationExtensions).Assembly);
    }
}
