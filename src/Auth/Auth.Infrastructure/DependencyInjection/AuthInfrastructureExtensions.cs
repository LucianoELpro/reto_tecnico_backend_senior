using Auth.Application.Abstractions.Persistence;
using Auth.Application.Abstractions.Security;
using Auth.Infrastructure.Persistence;
using Auth.Infrastructure.Persistence.Repositories;
using Auth.Infrastructure.Persistence.Seed;
using Auth.Infrastructure.Security;
using BuildingBlocks.Persistence.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Auth.Infrastructure.DependencyInjection;

public static class AuthInfrastructureExtensions
{
    public static IServiceCollection AddAuthInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Auth")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'ConnectionStrings:Auth'.");

        services.AddDbContext<AuthDbContext>(o => AuthDbContext.Configurar(o, connectionString));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AuthDbContext>());
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<SemillaUsuarios>();
        services.AddOptions<SemillaOptions>()
            .Bind(configuration.GetSection(SemillaOptions.Seccion))
            .Validate(o => o.EsValida(), "Semilla habilitada sin contraseñas: define Semilla:PasswordCargador y Semilla:PasswordLector.")
            .ValidateOnStart();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.Seccion))
            .ValidateDataAnnotations()
            .Validate(o => File.Exists(o.RutaLlavePrivada), "No existe la llave privada del JWT. Ejecuta scripts/generar-llaves.ps1.")
            .ValidateOnStart();
        services.AddSingleton<LlaveDeFirma>();
        services.AddSingleton<ITokenGenerator, JwtTokenGenerator>();
        services.AddSingleton<PasswordVerifier>();
        services.AddSingleton<IPasswordVerifier>(sp => sp.GetRequiredService<PasswordVerifier>());

        services.AddHealthChecks().AddDbContextCheck<AuthDbContext>("postgres", tags: ["ready"]);

        return services;
    }

    public static async Task InicializarBaseDeDatosAsync(this IServiceProvider services, CancellationToken cancellationToken)
    {
        var scope = services.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
            await db.MigrarConCandadoAsync(cancellationToken).ConfigureAwait(false);
            await scope.ServiceProvider.GetRequiredService<SemillaUsuarios>().EjecutarAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
