using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Persistence.DependencyInjection;

public static class OutboxServiceCollectionExtensions
{
    /// <summary>IOutbox escribe en la tabla outbox del DbContext del servicio.</summary>
    public static IServiceCollection AddOutbox<TContext>(this IServiceCollection services)
        where TContext : DbContext =>
        services.AddScoped<IOutbox, EfOutbox<TContext>>();
}
