using System.Security.Claims;
using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Web.Results;
using BuildingBlocks.Web.Security;
using Control.Application.Commands.SubirCarga;
using Control.Application.Common;
using Control.Application.Queries.ListarCargas;
using Control.Application.Queries.ObtenerCarga;

namespace Control.Api.Endpoints;

/// <summary>
/// Solo traducen HTTP ↔ comando/consulta. El usuario SIEMPRE sale del token, nunca del cuerpo ni de la URL:
/// así nadie puede subir ni ver cargas a nombre de otro.
/// </summary>
internal static class CargasEndpoints
{
    public const string PoliticaSubir = "cargas:crear";

    public static IEndpointRouteBuilder MapCargasEndpoints(this IEndpointRouteBuilder app)
    {
        var cargas = app.MapGroup("/cargas")
            .WithTags("Cargas")
            .RequireAuthorization();

        cargas.MapPost("/", SubirAsync)
            .RequireAuthorization(PoliticaSubir)
            // API con token en la cabecera, sin cookies: el antiforgery de formularios no aplica.
            .DisableAntiforgery()
            .WithName("SubirCarga")
            .WithSummary("Sube un Excel de productos")
            .WithDescription("Lo guarda, registra la carga en Pendiente y la encola para procesarla. Responde 202.")
            .Accepts<IFormFile>("multipart/form-data")
            .Produces<CargaCreadaDto>(StatusCodes.Status202Accepted)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

        cargas.MapGet("/", ListarAsync)
            .WithName("ListarCargas")
            .WithSummary("Historial de cargas del usuario, paginado")
            .Produces<Paginado<CargaResumenDto>>();

        cargas.MapGet("/{idCarga:long}", ObtenerAsync)
            .WithName("ObtenerCarga")
            .WithSummary("Estado actual e historial de transiciones de una carga")
            .Produces<CargaDetalleDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> SubirAsync(IFormFile archivo, ClaimsPrincipal usuario, IDispatcher dispatcher, CancellationToken ct)
    {
        var contenido = archivo.OpenReadStream();
        await using (contenido.ConfigureAwait(false))
        {
            var resultado = await dispatcher.SendAsync(
                new SubirCargaCommand(archivo.FileName, archivo.Length, contenido, usuario.ObtenerCorreo()), ct).ConfigureAwait(false);

            return resultado.ToHttpResult(c => TypedResults.Accepted($"/cargas/{c.IdCarga}", c));
        }
    }

    private static async Task<IResult> ListarAsync(ClaimsPrincipal usuario, IDispatcher dispatcher, CancellationToken ct, int pagina = 1, int tamano = 20) =>
        (await dispatcher.QueryAsync(new ListarCargasQuery(usuario.ObtenerCorreo(), pagina, tamano), ct).ConfigureAwait(false))
            .ToHttpResult();

    private static async Task<IResult> ObtenerAsync(long idCarga, ClaimsPrincipal usuario, IDispatcher dispatcher, CancellationToken ct) =>
        (await dispatcher.QueryAsync(new ObtenerCargaQuery(idCarga, usuario.ObtenerCorreo()), ct).ConfigureAwait(false))
            .ToHttpResult();
}
