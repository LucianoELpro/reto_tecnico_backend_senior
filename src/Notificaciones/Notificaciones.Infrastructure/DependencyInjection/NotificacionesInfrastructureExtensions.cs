using BuildingBlocks.Messaging.RabbitMq.Conexion;
using BuildingBlocks.Messaging.RabbitMq.DependencyInjection;
using BuildingBlocks.Persistence.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Notificaciones.Application.Abstractions;
using Notificaciones.Application.Common;
using Notificaciones.Infrastructure.Smtp;
using Notificaciones.Infrastructure.Persistence;
using Notificaciones.Infrastructure.Trazabilidad;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;

namespace Notificaciones.Infrastructure.DependencyInjection;

public static class NotificacionesInfrastructureExtensions
{
    public static IServiceCollection AddNotificacionesInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Notificaciones")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'ConnectionStrings:Notificaciones'.");

        services.TryAddSingleton(TimeProvider.System);
        services.AddDbContext<NotificacionesDbContext>(o => NotificacionesDbContext.Configurar(o, connectionString));
        services.AddNpgsqlDataSource(connectionString);
        services.AddScoped<IRegistroEnvios, RegistroEnviosEf>();
        services.AddScoped<ITrazabilidadCarga, TrazabilidadCargaDapper>();

        services.AddOptions<SmtpOptions>()
            .Bind(configuration.GetSection(SmtpOptions.Seccion))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddResiliencePipeline(MailKitEnviador.Pipeline, b => b
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(2),
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                ShouldHandle = new PredicateBuilder().Handle<Exception>(ex => ex is not OperationCanceledException),
            })
            .AddCircuitBreaker(new CircuitBreakerStrategyOptions
            {
                FailureRatio = 0.5,
                MinimumThroughput = 4,
                SamplingDuration = TimeSpan.FromSeconds(30),
                BreakDuration = TimeSpan.FromSeconds(30),
                ShouldHandle = new PredicateBuilder().Handle<Exception>(ex => ex is not OperationCanceledException),
            })
            .AddTimeout(TimeSpan.FromSeconds(15)));
        services.AddScoped<IEnviadorCorreo, MailKitEnviador>();

        services.AddRabbitMq(configuration);
        services.AddConsumidor<CargaFinalizadaMensaje, NotificacionesDbContext>(Topologia.ColaNotificaciones, configuration);

        services.AddHealthChecks().AddDbContextCheck<NotificacionesDbContext>("postgres", tags: ["ready"]);

        return services;
    }

    public static async Task InicializarBaseDeDatosAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        var scope = services.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            await scope.ServiceProvider.GetRequiredService<NotificacionesDbContext>().MigrarConCandadoAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
