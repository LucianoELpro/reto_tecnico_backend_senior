using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Messaging.RabbitMq.Conexion;
using BuildingBlocks.Messaging.RabbitMq.Consumo;
using BuildingBlocks.Messaging.RabbitMq.Outbox;
using BuildingBlocks.Messaging.RabbitMq.Publicacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BuildingBlocks.Messaging.RabbitMq.DependencyInjection;

public static class RabbitMqServiceCollectionExtensions
{
    /// <summary>Conexión, topología, publicador (IMessagePublisher) y health check de RabbitMQ.</summary>
    public static IServiceCollection AddRabbitMq(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<RabbitMqOptions>()
            .Bind(configuration.GetSection(RabbitMqOptions.Seccion))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<ConexionRabbitMq>();
        services.TryAddSingleton<RabbitMqPublisher>();
        services.TryAddSingleton<IMessagePublisher>(sp => sp.GetRequiredService<RabbitMqPublisher>());
        services.AddHealthChecks().AddCheck<RabbitMqHealthCheck>("rabbitmq", tags: ["ready"]);
        return services;
    }

    /// <summary>Publica en segundo plano los mensajes de la tabla outbox del DbContext indicado.</summary>
    public static IServiceCollection AddOutboxPublisher<TContext>(this IServiceCollection services, IConfiguration configuration)
        where TContext : DbContext
    {
        services.AddOptions<OutboxPublisherOptions>().Bind(configuration.GetSection(OutboxPublisherOptions.Seccion));
        services.AddHostedService<OutboxPublisherService<TContext>>();
        return services;
    }

    /// <summary>Consume la cola con IMessageHandler&lt;T&gt;, inbox en TContext, reintentos y DLQ.</summary>
    public static IServiceCollection AddConsumidor<T, TContext>(this IServiceCollection services, string cola, IConfiguration configuration)
        where TContext : DbContext
    {
        services.AddOptions<ConsumidorOptions>().Bind(configuration.GetSection(ConsumidorOptions.Seccion));
        services.AddSingleton<IHostedService>(sp => new RabbitMqConsumerService<T, TContext>(
            cola,
            sp.GetRequiredService<ConexionRabbitMq>(),
            sp.GetRequiredService<RabbitMqPublisher>(),
            sp.GetRequiredService<IServiceScopeFactory>(),
            sp.GetRequiredService<TimeProvider>(),
            sp.GetRequiredService<IOptions<ConsumidorOptions>>(),
            sp.GetRequiredService<ILogger<RabbitMqConsumerService<T, TContext>>>()));
        return services;
    }
}
