using BuildingBlocks.Web.DependencyInjection;

namespace Gateway.Api.DependencyInjection;

internal static class AutenticacionExtensions
{
    /// <summary>Nombre de la política que exigen las rutas protegidas en appsettings (ReverseProxy).</summary>
    public const string PoliticaAutenticado = "autenticado";

    /// <summary>
    /// Verificación del JWT (compartida en BuildingBlocks.Web) y la política "autenticado".
    /// El Gateway solo exige un token válido; los permisos (cargas:crear) los revisa cada servicio.
    /// </summary>
    public static IServiceCollection AddAutenticacionJwt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddJwtVerificacion(configuration);
        services.AddAuthorizationBuilder()
            .AddPolicy(PoliticaAutenticado, p => p.RequireAuthenticatedUser());
        return services;
    }
}
