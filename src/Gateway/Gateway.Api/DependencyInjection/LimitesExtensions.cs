using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace Gateway.Api.DependencyInjection;

/// <summary>Frenos por ventana de tiempo. Las rutas eligen su política en appsettings (ReverseProxy).</summary>
internal static class LimitesExtensions
{
    public const string General = "general";
    public const string Login = "login";
    public const string Subida = "subida";

    public static IServiceCollection AddLimites(this IServiceCollection services)
    {
        services.AddRateLimiter(o =>
        {
            // Login: 5 por minuto por IP, contra fuerza bruta de contraseñas.
            o.AddPolicy(Login, http => Ventana(PorIp(http), 5));

            // Subida de Excel: 10 por minuto por usuario.
            o.AddPolicy(Subida, http => Ventana(PorUsuarioOIp(http), 10));

            // Resto: 100 por minuto por usuario (o por IP si no hay token).
            o.AddPolicy(General, http => Ventana(PorUsuarioOIp(http), 100));

            o.OnRejected = async (contexto, ct) =>
            {
                var respuesta = contexto.HttpContext.Response;
                if (contexto.Lease.TryGetMetadata(MetadataName.RetryAfter, out var espera))
                {
                    respuesta.Headers.RetryAfter = ((int)Math.Ceiling(espera.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                }

                respuesta.StatusCode = StatusCodes.Status429TooManyRequests;
                await TypedResults.Problem(
                        statusCode: StatusCodes.Status429TooManyRequests,
                        title: "gateway.demasiadas_peticiones",
                        detail: "Demasiadas peticiones. Espera unos segundos y vuelve a intentar.")
                    .ExecuteAsync(contexto.HttpContext)
                    .ConfigureAwait(false);
            };
        });

        return services;
    }

    private static RateLimitPartition<string> Ventana(string clave, int permitidas) =>
        RateLimitPartition.GetFixedWindowLimiter(clave, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permitidas,
            Window = TimeSpan.FromMinutes(1),
        });

    private static string PorIp(HttpContext http) =>
        "ip:" + (http.Connection.RemoteIpAddress?.ToString() ?? "desconocida");

    private static string PorUsuarioOIp(HttpContext http) =>
        http.User.FindFirstValue("sub") is { } usuario ? "usuario:" + usuario : PorIp(http);
}
