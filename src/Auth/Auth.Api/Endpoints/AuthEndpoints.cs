using Auth.Application.Commands.Login;
using Auth.Application.Commands.Refresh;
using Auth.Application.Common;
using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Web.Results;

namespace Auth.Api.Endpoints;

/// <summary>
/// Solo traducen HTTP ↔ comando. Toda la lógica está en los handlers:
/// el endpoint recibe el JSON, lo manda por el Dispatcher y convierte el Result en respuesta HTTP.
/// </summary>
internal static class AuthEndpoints
{
    public const string PoliticaLimite = "auth";

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/auth")
            .WithTags("Auth")
            .RequireRateLimiting(PoliticaLimite);

        auth.MapPost("/login", LoginAsync)
            .WithName("Login")
            .WithSummary("Inicia sesión con correo y contraseña")
            .WithDescription("Devuelve un access token JWT (15 min) y un refresh token (7 días).")
            .Produces<TokenResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        auth.MapPost("/refresh", RefreshAsync)
            .WithName("Refresh")
            .WithSummary("Renueva el par de tokens")
            .WithDescription("Rota el refresh token. Reutilizar uno ya rotado revoca toda la sesión.")
            .Produces<TokenResponse>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        return app;
    }

    private static async Task<IResult> LoginAsync(LoginCommand command, IDispatcher dispatcher, CancellationToken ct) =>
        (await dispatcher.SendAsync(command, ct).ConfigureAwait(false)).ToHttpResult();

    private static async Task<IResult> RefreshAsync(RefreshCommand command, IDispatcher dispatcher, CancellationToken ct) =>
        (await dispatcher.SendAsync(command, ct).ConfigureAwait(false)).ToHttpResult();
}
