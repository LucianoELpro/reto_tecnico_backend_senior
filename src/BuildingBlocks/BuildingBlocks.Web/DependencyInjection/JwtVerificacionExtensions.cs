using BuildingBlocks.Web.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BuildingBlocks.Web.DependencyInjection;

public static class JwtVerificacionExtensions
{
    public static IServiceCollection AddJwtVerificacion(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtVerificacionOptions>()
            .Bind(configuration.GetSection(JwtVerificacionOptions.Seccion))
            .ValidateDataAnnotations()
            .Validate(o => File.Exists(o.RutaLlavePublica), "No existe la llave pública del JWT. Ejecuta scripts/generar-llaves.ps1.")
            .ValidateOnStart();
        services.AddSingleton<LlaveDeVerificacion>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtVerificacionOptions>, LlaveDeVerificacion>((bearer, jwt, llave) =>
            {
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

        return services;
    }
}
