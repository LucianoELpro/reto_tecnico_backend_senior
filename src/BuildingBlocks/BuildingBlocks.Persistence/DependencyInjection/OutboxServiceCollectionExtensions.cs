using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Persistence.DependencyInjection;

public static class OutboxServiceCollectionExtensions
{
    public static IServiceCollection AddOutbox<TContext>(this IServiceCollection services)
        where TContext : DbContext =>
        services.AddScoped<IOutbox, EfOutbox<TContext>>();
}
