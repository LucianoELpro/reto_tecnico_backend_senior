using BuildingBlocks.Application.Abstractions.Correlation;
using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Results;
using Control.Application.Abstractions.Persistence;
using Control.Application.Abstractions.Storage;
using Control.Application.Abstractions.Trazabilidad;
using Control.Application.Commands.SubirCarga;
using Control.Application.Common;
using Control.Application.DependencyInjection;
using Control.Domain.Cargas;
using Control.Tests.Fakes;
using Microsoft.Extensions.DependencyInjection;

namespace Control.Tests.Application.Commands;

/// <summary>Se prueba por el Dispatcher real: así entran también los decoradores de validación y logging.</summary>
public sealed class SubirCargaCommandHandlerTests : IAsyncDisposable
{
    private static readonly byte[] Xlsx = [0x50, 0x4B, 0x03, 0x04, 1, 2, 3, 4];

    private readonly FakeCargas _cargas = new();
    private readonly FakeAlmacenamiento _almacenamiento = new();
    private readonly FakeTrazabilidad _trazabilidad = new();
    private readonly FakeOutbox _outbox = new();
    private readonly ServiceProvider _sp;

    public SubirCargaCommandHandlerTests()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddControlApplication();
        services.Configure<OpcionesCarga>(o => { });
        services.AddSingleton<ICargaRepository>(_cargas);
        services.AddSingleton<IUnitOfWork>(_cargas);
        services.AddSingleton<IAlmacenamientoArchivos>(_almacenamiento);
        services.AddSingleton<ITrazabilidadCarga>(_trazabilidad);
        services.AddSingleton<IOutbox>(_outbox);
        services.AddSingleton<ICorrelationContext, FakeCorrelation>();
        _sp = services.BuildServiceProvider();
    }

    private Task<Result<CargaCreadaDto>> SubirAsync(string nombre, byte[] contenido, long? tamano = null) =>
        _sp.GetRequiredService<IDispatcher>().SendAsync(
            new SubirCargaCommand(nombre, tamano ?? contenido.Length, new MemoryStream(contenido), "cargador@reto.local"),
            TestContext.Current.CancellationToken);

    [Fact]
    public async Task Subir_ArchivoValido_CreaPendienteSubeYEncolaMensaje()
    {
        var resultado = await SubirAsync("productos.xlsx", Xlsx);

        resultado.IsSuccess.ShouldBeTrue();
        resultado.Value.IdCarga.ShouldBe(1);
        var carga = _cargas.Agregadas.ShouldHaveSingleItem();
        carga.Estado.ShouldBe(EstadoCarga.Pendiente);
        carga.RutaArchivo.ShouldBe("seaweed://cargas/1/productos.xlsx");
        _almacenamiento.Subidos.ShouldBe(["/cargas/1/productos.xlsx"]);

        var (routingKey, mensaje) = _outbox.Mensajes.ShouldHaveSingleItem();
        routingKey.ShouldBe("carga.registrada");
        var sobre = mensaje.ShouldBeOfType<MessageEnvelope<CargaRegistradaMensaje>>();
        sobre.CorrelationId.ShouldBe("corr-prueba");
        sobre.Payload.ShouldBe(new CargaRegistradaMensaje(1, "seaweed://cargas/1/productos.xlsx", "cargador@reto.local"));
    }

    [Fact]
    public async Task Subir_ExcedeTamano_DevuelveValidationSinSubir()
    {
        var resultado = await SubirAsync("productos.xlsx", Xlsx, tamano: 10_485_761);

        resultado.Error!.Type.ShouldBe(ErrorType.Validation);
        _almacenamiento.Subidos.ShouldBeEmpty();
        _cargas.Agregadas.ShouldBeEmpty();
    }

    [Fact]
    public async Task Subir_ExtensionCsv_DevuelveValidation()
    {
        var resultado = await SubirAsync("productos.csv", Xlsx);

        resultado.Error!.Type.ShouldBe(ErrorType.Validation);
        resultado.Error.Details!.Keys.ShouldContain(nameof(SubirCargaCommand.NombreArchivo));
    }

    [Fact]
    public async Task Subir_RenombradoSinFirmaZip_DevuelveValidation()
    {
        var resultado = await SubirAsync("productos.xlsx", "Periodo,Codigo\n"u8.ToArray());

        resultado.Error!.Type.ShouldBe(ErrorType.Validation);
        resultado.Error.Details!.Keys.ShouldContain(nameof(SubirCargaCommand.Contenido));
        _almacenamiento.Subidos.ShouldBeEmpty();
    }

    [Fact]
    public async Task Subir_AlmacenamientoCae_TransicionaAFallidaYDevuelveUnavailable()
    {
        _almacenamiento.Caido = true;

        var resultado = await SubirAsync("productos.xlsx", Xlsx);

        resultado.Error!.Type.ShouldBe(ErrorType.Unavailable);
        _trazabilidad.Transiciones.ShouldBe([(1L, EstadoCarga.Fallida)]);
        _outbox.Mensajes.ShouldBeEmpty();
    }

    public ValueTask DisposeAsync() => _sp.DisposeAsync();
}
