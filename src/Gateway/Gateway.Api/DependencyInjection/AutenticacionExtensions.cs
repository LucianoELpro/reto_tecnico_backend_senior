using Gateway.Api.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Gateway.Api.DependencyInjection;

internal static class AutenticacionExtensions
{
    /// <summary>Nombre de la política que exigen las rutas protegidas en appsettings (ReverseProxy).</summary>
    public const string PoliticaAutenticado = "autenticado";

    /// <summary>Valida el JWT de Auth (firma RS256, emisor, audiencia y vencimiento) con la llave pública.</summary>
    public static IServiceCollection AddAutenticacionJwt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.Seccion))
            .ValidateDataAnnotations()
            .Validate(o => File.Exists(o.RutaLlavePublica), "No existe la llave pública del JWT. Ejecuta scripts/generar-llaves.ps1.")
            .ValidateOnStart();
        services.AddSingleton<LlaveDeVerificacion>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>, LlaveDeVerificacion>((bearer, jwt, llave) =>
            {
                // Conserva los nombres de los claims tal cual vienen (sub, email, permisos).
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Value.Emisor,
                    ValidAudience = jwt.Value.Audiencia,
                    IssuerSigningKey = llave.Llave,
                    ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = "sub",
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(PoliticaAutenticado, p => p.RequireAuthenticatedUser());

        return services;
    }
}
