using BuildingBlocks.Application.DependencyInjection;
using Control.Application.Common;
using Microsoft.Extensions.DependencyInjection;

namespace Control.Application.DependencyInjection;

public static class ControlApplicationExtensions
{
    public static IServiceCollection AddControlApplication(this IServiceCollection services)
    {
        services.AddOptions<OpcionesCarga>();
        return services.AddCqrs(typeof(ControlApplicationExtensions).Assembly);
    }
}
