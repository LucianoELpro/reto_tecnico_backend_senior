using BuildingBlocks.Application.Abstractions.Correlation;
using BuildingBlocks.Application.Results;
using BuildingBlocks.Web.DependencyInjection;
using BuildingBlocks.Web.Correlation;
using BuildingBlocks.Web.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Tests.Web;

public sealed class WebTests
{
    [Theory]
    [InlineData(ErrorType.NotFound, 404)]
    [InlineData(ErrorType.Conflict, 409)]
    [InlineData(ErrorType.Forbidden, 403)]
    [InlineData(ErrorType.Unauthorized, 401)]
    [InlineData(ErrorType.Unavailable, 503)]
    public void ToHttpResult_Fallo_UsaElCodigoDelTipoDeError(ErrorType tipo, int esperado)
    {
        var http = Result<int>.Failure(new Error("x", "y", tipo)).ToHttpResult();

        http.ShouldBeOfType<ProblemHttpResult>().StatusCode.ShouldBe(esperado);
    }

    [Fact]
    public void ToHttpResult_Validacion_Devuelve400ConErroresPorCampo()
    {
        var detalles = new Dictionary<string, string[]> { ["Nombre"] = ["Requerido"] };

        var http = Result<int>.Failure(Error.Validation("validacion", "msg", detalles)).ToHttpResult();

        var problema = http.ShouldBeOfType<ValidationProblem>();
        problema.StatusCode.ShouldBe(400);
        problema.ProblemDetails.Errors.ShouldContainKey("Nombre");
    }

    [Fact]
    public void ToHttpResult_Exito_Devuelve200ConElValor()
    {
        var http = Result<int>.Success(42).ToHttpResult();

        http.ShouldBeOfType<Ok<int>>().Value.ShouldBe(42);
    }

    [Fact]
    public void Result_LeerValorDeUnFallo_Lanza()
    {
        var result = Result<int>.Failure(Error.NotFound("x", "y"));

        Should.Throw<InvalidOperationException>(() => result.Value);
    }

    [Fact]
    public async Task CorrelationMiddleware_ConHeaderValido_LoReusaYLoDevuelve()
    {
        var (context, correlation) = CrearContexto("abc-123");

        await new CorrelationIdMiddleware(_ => Task.CompletedTask).InvokeAsync(context, correlation);

        correlation.CorrelationId.ShouldBe("abc-123");
        context.Response.Headers[CorrelationHeader.Name].ToString().ShouldBe("abc-123");
    }

    [Theory]
    [InlineData("")]
    [InlineData("hola\nFALSO log")]
    [InlineData("<script>")]
    public async Task CorrelationMiddleware_SinHeaderOInvalido_GeneraUnoNuevo(string recibido)
    {
        var (context, correlation) = CrearContexto(recibido);

        await new CorrelationIdMiddleware(_ => Task.CompletedTask).InvokeAsync(context, correlation);

        correlation.CorrelationId.ShouldNotBe(recibido);
        correlation.CorrelationId.Length.ShouldBe(32);
    }

    private static (HttpContext Context, ICorrelationContext Correlation) CrearContexto(string header)
    {
        var services = new ServiceCollection().AddLogging().AddBuildingBlocksWeb().BuildServiceProvider();
        var context = new DefaultHttpContext { RequestServices = services };
        if (header.Length > 0)
        {
            context.Request.Headers[CorrelationHeader.Name] = header;
        }

        return (context, services.GetRequiredService<ICorrelationContext>());
    }
}
