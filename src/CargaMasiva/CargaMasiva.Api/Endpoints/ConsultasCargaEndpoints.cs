using System.Security.Claims;
using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Web.Results;
using BuildingBlocks.Web.Security;
using CargaMasiva.Application.Common;
using CargaMasiva.Application.Queries.ListarFallidos;
using CargaMasiva.Application.Queries.ListarRegistros;
using CargaMasiva.Application.Queries.ObtenerResumen;

namespace CargaMasiva.Api.Endpoints;

/// <summary>Consultas del resultado de una carga. El usuario sale del token: solo se ven cargas propias.</summary>
internal static class ConsultasCargaEndpoints
{
    public static IEndpointRouteBuilder MapConsultasCargaEndpoints(this IEndpointRouteBuilder app)
    {
        var cargas = app.MapGroup("/cargas/{idCarga:long}")
            .WithTags("Resultado de la carga")
            .RequireAuthorization();

        cargas.MapGet("/registros", RegistrosAsync)
            .WithName("ListarRegistros")
            .WithSummary("Productos que insertó la carga, paginados")
            .Produces<Paginado<RegistroDto>>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        cargas.MapGet("/fallidos", FallidosAsync)
            .WithName("ListarFallidos")
            .WithSummary("Filas que no entraron: número de fila, motivo y datos crudos")
            .Produces<Paginado<FallidoDto>>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        cargas.MapGet("/resumen", ResumenAsync)
            .WithName("ObtenerResumen")
            .WithSummary("Leídas, válidas, inválidas, vacías, insertadas y existentes")
            .Produces<ResumenDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> RegistrosAsync(
        long idCarga, ClaimsPrincipal usuario, IDispatcher dispatcher, CancellationToken ct, int pagina = 1, int tamano = 20) =>
        (await dispatcher.QueryAsync(new ListarRegistrosQuery(idCarga, usuario.ObtenerCorreo(), pagina, tamano), ct).ConfigureAwait(false))
            .ToHttpResult();

    private static async Task<IResult> FallidosAsync(
        long idCarga, ClaimsPrincipal usuario, IDispatcher dispatcher, CancellationToken ct, int pagina = 1, int tamano = 20) =>
        (await dispatcher.QueryAsync(new ListarFallidosQuery(idCarga, usuario.ObtenerCorreo(), pagina, tamano), ct).ConfigureAwait(false))
            .ToHttpResult();

    private static async Task<IResult> ResumenAsync(long idCarga, ClaimsPrincipal usuario, IDispatcher dispatcher, CancellationToken ct) =>
        (await dispatcher.QueryAsync(new ObtenerResumenQuery(idCarga, usuario.ObtenerCorreo()), ct).ConfigureAwait(false))
            .ToHttpResult();
}
