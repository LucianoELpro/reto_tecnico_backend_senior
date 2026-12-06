using BuildingBlocks.Messaging.RabbitMq.Conexion;
using BuildingBlocks.Messaging.RabbitMq.DependencyInjection;
using BuildingBlocks.Persistence.Dapper;
using BuildingBlocks.Persistence.Migrations;
using CargaMasiva.Application.Abstractions.Archivos;
using CargaMasiva.Application.Abstractions.Persistence;
using CargaMasiva.Application.Abstractions.Trazabilidad;
using CargaMasiva.Application.Common;
using CargaMasiva.Infrastructure.Excel;
using CargaMasiva.Infrastructure.Persistence;
using CargaMasiva.Infrastructure.Persistence.Adaptadores;
using CargaMasiva.Infrastructure.Persistence.Lectura;
using CargaMasiva.Infrastructure.Storage;
using CargaMasiva.Infrastructure.Trazabilidad;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CargaMasiva.Infrastructure.DependencyInjection;

public static class CargaMasivaInfrastructureExtensions
{
    /// <summary>PostgreSQL (EF Core, Dapper y COPY), SeaweedFS, Excel y RabbitMQ (consumidor + outbox).</summary>
    public static IServiceCollection AddCargaMasivaInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Carga")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'ConnectionStrings:Carga'.");

        DapperPostgres.Configurar();
        services.AddDbContext<CargaDbContext>(o => CargaDbContext.Configurar(o, connectionString));
        services.AddNpgsqlDataSource(connectionString);
        services.AddScoped<IReservaPeriodos, ReservaPeriodosDapper>();
        services.AddScoped<IStagingFilas, StagingFilasNpgsql>();
        services.AddScoped<IConsolidador, ConsolidadorDapper>();
        services.AddScoped<IPublicadorFinalizacion, PublicadorFinalizacionOutbox>();
        services.AddScoped<ITrazabilidadCarga, TrazabilidadCargaDapper>();
        services.AddScoped<ILecturaCarga, LecturaCargaDapper>();
        services.AddSingleton<ILectorExcel, ExcelDataReaderLector>();

        services.AddOptions<SeaweedFsOptions>()
            .Bind(configuration.GetSection(SeaweedFsOptions.Seccion))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddHttpClient<IDescargaArchivos, SeaweedFsDescarga>((sp, http) =>
                http.BaseAddress = sp.GetRequiredService<IOptions<SeaweedFsOptions>>().Value.UrlFiler)
            .AddStandardResilienceHandler(o =>
            {
                o.Retry.MaxRetryAttempts = 3;
                o.Retry.Delay = TimeSpan.FromSeconds(1);
                o.AttemptTimeout.Timeout = TimeSpan.FromSeconds(10);
                o.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
                o.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(45);
            });

        // Mensajería: consume carga.registrada (con inbox, reintentos y DLQ) y publica carga.finalizada desde el outbox.
        services.AddRabbitMq(configuration);
        services.AddConsumidor<CargaRegistradaMensaje, CargaDbContext>(Topologia.ColaCargaMasiva, configuration);
        services.AddOutboxPublisher<CargaDbContext>(configuration);

        services.AddHealthChecks().AddDbContextCheck<CargaDbContext>("postgres", tags: ["ready"]);

        return services;
    }

    /// <summary>Migra el esquema "carga" (con candado entre réplicas).</summary>
    public static async Task InicializarBaseDeDatosAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        var scope = services.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            await scope.ServiceProvider.GetRequiredService<CargaDbContext>().MigrarConCandadoAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
