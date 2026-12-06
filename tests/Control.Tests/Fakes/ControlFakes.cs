using BuildingBlocks.Application.Abstractions.Correlation;
using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Results;
using Control.Application.Abstractions.Persistence;
using Control.Application.Abstractions.Storage;
using Control.Application.Abstractions.Trazabilidad;
using Control.Domain.Cargas;

namespace Control.Tests.Fakes;

/// <summary>Simula la base: al guardar, a la carga nueva le asigna un Id como haría la identidad de PostgreSQL.</summary>
internal sealed class FakeCargas : ICargaRepository, IUnitOfWork
{
    private long _siguienteId = 1;

    public List<CargaArchivo> Agregadas { get; } = [];

    public int Guardados { get; private set; }

    public void Agregar(CargaArchivo carga) => Agregadas.Add(carga);

    public Task GuardarAsync(CancellationToken cancellationToken)
    {
        foreach (var carga in Agregadas.Where(c => c.Id == 0))
        {
            typeof(CargaArchivo).GetProperty(nameof(CargaArchivo.Id))!.SetValue(carga, _siguienteId++);
        }

        Guardados++;
        return Task.CompletedTask;
    }
}

internal sealed class FakeAlmacenamiento : IAlmacenamientoArchivos
{
    public bool Caido { get; set; }

    public List<string> Subidos { get; } = [];

    public Task<string> SubirAsync(string ruta, Stream contenido, CancellationToken cancellationToken)
    {
        if (Caido)
        {
            throw new AlmacenamientoNoDisponibleException("caído");
        }

        Subidos.Add(ruta);
        return Task.FromResult("seaweed:/" + ruta);
    }
}

internal sealed class FakeTrazabilidad : ITrazabilidadCarga
{
    public List<(long Id, EstadoCarga Estado)> Transiciones { get; } = [];

    public Task<Result> TransicionarAsync(long idCarga, EstadoCarga nuevo, string origen, string? detalle, CancellationToken cancellationToken)
    {
        Transiciones.Add((idCarga, nuevo));
        return Task.FromResult(Result.Success());
    }
}

internal sealed class FakeOutbox : IOutbox
{
    public List<(string RoutingKey, object Mensaje)> Mensajes { get; } = [];

    public void Agregar<T>(string routingKey, MessageEnvelope<T> message) => Mensajes.Add((routingKey, message!));
}

internal sealed class FakeCorrelation : ICorrelationContext
{
    public string CorrelationId => "corr-prueba";
}
