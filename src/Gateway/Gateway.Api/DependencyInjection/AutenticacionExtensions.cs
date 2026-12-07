using BuildingBlocks.Web.DependencyInjection;

namespace Gateway.Api.DependencyInjection;

internal static class AutenticacionExtensions
{
    public const string PoliticaAutenticado = "autenticado";

    public static IServiceCollection AddAutenticacionJwt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddJwtVerificacion(configuration);
        services.AddAuthorizationBuilder()
            .AddPolicy(PoliticaAutenticado, p => p.RequireAuthenticatedUser());
        return services;
    }
}
