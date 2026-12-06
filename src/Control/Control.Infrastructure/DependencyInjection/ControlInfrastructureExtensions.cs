using BuildingBlocks.Messaging.RabbitMq.DependencyInjection;
using BuildingBlocks.Persistence.Dapper;
using BuildingBlocks.Persistence.DependencyInjection;
using BuildingBlocks.Persistence.Migrations;
using Control.Application.Abstractions.Persistence;
using Control.Application.Abstractions.Storage;
using Control.Application.Abstractions.Trazabilidad;
using Control.Application.Common;
using Control.Infrastructure.Persistence;
using Control.Infrastructure.Persistence.Lectura;
using Control.Infrastructure.Persistence.Repositories;
using Control.Infrastructure.Storage;
using Control.Infrastructure.Trazabilidad;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Control.Infrastructure.DependencyInjection;

public static class ControlInfrastructureExtensions
{
    /// <summary>Implementaciones de los puertos de Control.Application: PostgreSQL, SeaweedFS y RabbitMQ.</summary>
    public static IServiceCollection AddControlInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Control")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'ConnectionStrings:Control'.");

        services.AddOptions<OpcionesCarga>()
            .Bind(configuration.GetSection(OpcionesCarga.Seccion))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Escritura (EF Core) y lectura (Dapper) sobre el mismo esquema.
        DapperPostgres.Configurar();
        services.AddDbContext<ControlDbContext>(o => ControlDbContext.Configurar(o, connectionString));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ControlDbContext>());
        services.AddScoped<ICargaRepository, CargaRepository>();
        services.AddOutbox<ControlDbContext>();
        services.AddNpgsqlDataSource(connectionString);
        services.AddScoped<ILecturaCargas, LecturaCargasDapper>();
        services.AddScoped<ITrazabilidadCarga, TrazabilidadCargaDapper>();

        // Almacenamiento de archivos con resiliencia estándar:
        // reintentos (espera exponencial con azar), circuit breaker y timeout por intento y total.
        services.AddOptions<SeaweedFsOptions>()
            .Bind(configuration.GetSection(SeaweedFsOptions.Seccion))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddHttpClient<IAlmacenamientoArchivos, SeaweedFsAlmacenamiento>((sp, http) =>
                http.BaseAddress = sp.GetRequiredService<IOptions<SeaweedFsOptions>>().Value.UrlFiler)
            .AddStandardResilienceHandler(o =>
            {
                o.Retry.MaxRetryAttempts = 3;
                o.Retry.Delay = TimeSpan.FromSeconds(1);
                o.AttemptTimeout.Timeout = TimeSpan.FromSeconds(10);
                o.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
                o.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(45);
            });

        // Mensajería: el outbox se publica en segundo plano.
        services.AddRabbitMq(configuration);
        services.AddOutboxPublisher<ControlDbContext>(configuration);

        services.AddHealthChecks().AddDbContextCheck<ControlDbContext>("postgres", tags: ["ready"]);

        return services;
    }

    /// <summary>Migra el esquema "control" (con candado entre réplicas).</summary>
    public static async Task InicializarBaseDeDatosAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        var scope = services.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            await scope.ServiceProvider.GetRequiredService<ControlDbContext>()
                .MigrarConCandadoAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
