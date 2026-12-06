using BuildingBlocks.Application.Results;
using Notificaciones.Application.Commands.EnviarNotificacion;
using Notificaciones.Application.Common;
using Notificaciones.Application.Plantillas;
using Notificaciones.Domain.Cargas;
using Notificaciones.Tests.Fakes;

namespace Notificaciones.Tests.Application;

public sealed class EnviarNotificacionCommandHandlerTests
{
    private static readonly IPlantillaCorreo[] Plantillas =
        [new PlantillaFinalizado(), new PlantillaRechazada(), new PlantillaBloqueada(), new PlantillaFallida()];

    private readonly FakeEnviador _enviador = new();
    private readonly FakeRegistro _registro = new();
    private readonly FakeTrazabilidad _trazabilidad = new();

    private Task<Result<bool>> EnviarAsync(string resultado, Guid? messageId = null, string? detalle = "200 insertados") =>
        new EnviarNotificacionCommandHandler(Plantillas, _enviador, _registro, _trazabilidad).HandleAsync(
            new EnviarNotificacionCommand(
                messageId ?? Guid.CreateVersion7(),
                new CargaFinalizadaMensaje(9, "ana@reto.local", DateTimeOffset.UtcNow, resultado, detalle)),
            TestContext.Current.CancellationToken);

    [Fact]
    public async Task Enviar_ResultadoFinalizado_EnviaYTransicionaANotificado()
    {
        (await EnviarAsync("Finalizado")).Value.ShouldBeTrue();

        var correo = _enviador.Correos.ShouldHaveSingleItem();
        correo.Para.ShouldBe("ana@reto.local");
        correo.Asunto.ShouldContain("procesada correctamente");
        _trazabilidad.Estados.ShouldBe([EstadoCarga.Notificado]);
    }

    [Theory]
    [InlineData("Rechazada")]
    [InlineData("Bloqueada")]
    [InlineData("Fallida")]
    public async Task Enviar_ResultadoRechazada_EnviaSinTransicionar(string resultado)
    {
        await EnviarAsync(resultado);

        _enviador.Enviados.ShouldBe(1);
        _trazabilidad.Estados.ShouldBeEmpty();
    }

    [Fact]
    public async Task Enviar_MismoMensajeDosVeces_EnviaUnSoloCorreo()
    {
        var messageId = Guid.CreateVersion7();

        (await EnviarAsync("Finalizado", messageId)).Value.ShouldBeTrue();
        (await EnviarAsync("Finalizado", messageId)).Value.ShouldBeFalse();

        _enviador.Enviados.ShouldBe(1);
    }

    [Fact]
    public async Task Enviar_TransicionFalla_DevuelveErrorParaReintentarSinReenviar()
    {
        _trazabilidad.Respuesta = Result.Failure(Error.Conflict("x", "aún no está Finalizado"));
        var messageId = Guid.CreateVersion7();

        (await EnviarAsync("Finalizado", messageId)).IsFailure.ShouldBeTrue();
        _trazabilidad.Respuesta = Result.Success();
        (await EnviarAsync("Finalizado", messageId)).IsSuccess.ShouldBeTrue();

        _enviador.Enviados.ShouldBe(1);
    }

    [Fact]
    public async Task Enviar_DetalleConHtml_SeCodifica()
    {
        await EnviarAsync("Fallida", detalle: "<script>alert(1)</script>");

        _enviador.Correos.ShouldHaveSingleItem().CuerpoHtml.ShouldNotContain("<script>");
    }

    [Theory]
    [InlineData("Finalizado")]
    [InlineData("Rechazada")]
    [InlineData("Bloqueada")]
    [InlineData("Fallida")]
    public void Plantillas_CadaResultadoTieneUnaSola(string resultado) =>
        Plantillas.Count(p => p.Aplica(resultado)).ShouldBe(1);

    [Fact]
    public async Task Enviar_ResultadoDesconocido_DevuelveValidation() =>
        (await EnviarAsync("Otro")).Error!.Type.ShouldBe(ErrorType.Validation);
}
