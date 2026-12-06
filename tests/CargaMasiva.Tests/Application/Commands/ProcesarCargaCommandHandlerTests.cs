using BuildingBlocks.Application.Results;
using CargaMasiva.Application.Abstractions.Persistence;
using CargaMasiva.Application.Commands.ProcesarCarga;
using CargaMasiva.Application.Common;
using CargaMasiva.Domain.Cargas;
using CargaMasiva.Domain.Filas;
using CargaMasiva.Tests.Fakes;

namespace CargaMasiva.Tests.Application.Commands;

public sealed class ProcesarCargaCommandHandlerTests
{
    private readonly FakeTrazabilidad _trazabilidad = new();
    private readonly FakeDescarga _descarga = new();
    private readonly FakeLector _lector = new();
    private readonly FakeReserva _reserva = new();
    private readonly FakeStaging _staging = new();
    private readonly FakeFinalizacion _finalizacion = new();

    private Task<Result<ResultadoProceso>> ProcesarAsync() =>
        new ProcesarCargaCommandHandler(_trazabilidad, _descarga, _lector, _reserva, _staging, _staging, _finalizacion, TimeProvider.System)
            .HandleAsync(new ProcesarCargaCommand(7, "seaweed://cargas/7/a.xlsx", "ana@reto.local", "corr-7"), TestContext.Current.CancellationToken);

    private void ConFilas(params FilaCruda[] filas) => _lector.Filas.AddRange(filas);

    [Fact]
    public async Task Procesar_ArchivoValido_TerminaFinalizadoYPublica()
    {
        ConFilas(new FilaCruda(2, "2025-02", "P1", "A", "1"), new FilaCruda(3, "2025-01", "P2", "B", "2"));

        var resultado = await ProcesarAsync();

        resultado.Value.ShouldBe(ResultadoProceso.Finalizado);
        _trazabilidad.Estados.ShouldBe([EstadoCarga.EnProceso, EstadoCarga.Cargado, EstadoCarga.Finalizado]);
        _reserva.Pedidos.ShouldBe(["2025-01", "2025-02"]);
        _reserva.Confirmada.ShouldBeTrue();
        _staging.Validas.Count.ShouldBe(2);
        var mensaje = _finalizacion.Publicados.ShouldHaveSingleItem();
        mensaje.Payload.Resultado.ShouldBe("Finalizado");
        mensaje.Payload.Usuario.ShouldBe("ana@reto.local");
        mensaje.CorrelationId.ShouldBe("corr-7");
        mensaje.MessageId.ShouldBe(IdMensaje.Para("carga.finalizada", 7));
    }

    [Fact]
    public async Task Procesar_PeriodoConfirmado_TerminaRechazadaYNoConsolida()
    {
        ConFilas(new FilaCruda(2, "2025-01", "P1", "A", "1"));
        _reserva.Respuesta = ResultadoReserva.Rechazada;

        var resultado = await ProcesarAsync();

        resultado.Value.ShouldBe(ResultadoProceso.Rechazada);
        _staging.Consolidada.ShouldBeFalse();
        _staging.SoloAuditoria.ShouldBeTrue();
        _trazabilidad.Estados.ShouldBe([EstadoCarga.EnProceso, EstadoCarga.Rechazada]);
        _finalizacion.Publicados.ShouldHaveSingleItem().Payload.Resultado.ShouldBe("Rechazada");
    }

    [Fact]
    public async Task Procesar_PeriodoActivo_TerminaBloqueada()
    {
        ConFilas(new FilaCruda(2, "2025-01", "P1", "A", "1"));
        _reserva.Respuesta = ResultadoReserva.Bloqueada;

        (await ProcesarAsync()).Value.ShouldBe(ResultadoProceso.Bloqueada);
        _trazabilidad.Estados.Last().ShouldBe(EstadoCarga.Bloqueada);
        _staging.Consolidada.ShouldBeFalse();
    }

    [Fact]
    public async Task Procesar_FormatoInvalido_TerminaFallidaSinReintento()
    {
        _lector.FormatoInvalido = true;

        // No lanza excepción: el consumidor confirma el mensaje y no lo reintenta.
        var resultado = await ProcesarAsync();

        resultado.Value.ShouldBe(ResultadoProceso.Fallida);
        _reserva.Liberada.ShouldBeTrue();
        _trazabilidad.Estados.ShouldBe([EstadoCarga.EnProceso, EstadoCarga.Fallida]);
        _finalizacion.Publicados.ShouldHaveSingleItem().Payload.Detalle!.ShouldContain("CodigoProducto");
    }

    [Fact]
    public async Task Procesar_ArchivoNoExiste_TerminaFallida()
    {
        _descarga.NoExiste = true;

        (await ProcesarAsync()).Value.ShouldBe(ResultadoProceso.Fallida);
    }

    [Fact]
    public async Task Procesar_FilasInvalidasYVacias_SeAuditanYNoSeInsertan()
    {
        ConFilas(
            new FilaCruda(2, "2025-01", "P1", "A", "1"),
            new FilaCruda(3, "2025-13", "P2", "B", "2"),
            new FilaCruda(4, null, null, null, null),
            new FilaCruda(5, "2025-01", "P3", "C", "abc"));

        await ProcesarAsync();

        _staging.Validas.Select(v => v.CodigoProducto).ShouldBe(["P1"]);
        _staging.Invalidas.Select(i => i.NumeroFila).ShouldBe([3, 5]);
        _staging.Vacias.ShouldBe(1);
    }

    [Fact]
    public async Task Procesar_SoloEncabezados_TerminaFinalizadoConCero()
    {
        var resultado = await ProcesarAsync();

        resultado.Value.ShouldBe(ResultadoProceso.Finalizado);
        _finalizacion.Publicados.ShouldHaveSingleItem().Payload.Detalle!.ShouldStartWith("0 insertados");
    }
}
