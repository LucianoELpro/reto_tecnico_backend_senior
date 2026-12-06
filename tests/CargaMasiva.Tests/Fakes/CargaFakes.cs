using System.Runtime.CompilerServices;
using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Results;
using CargaMasiva.Application.Abstractions.Archivos;
using CargaMasiva.Application.Abstractions.Persistence;
using CargaMasiva.Application.Abstractions.Trazabilidad;
using CargaMasiva.Application.Common;
using CargaMasiva.Domain.Cargas;
using CargaMasiva.Domain.Filas;

namespace CargaMasiva.Tests.Fakes;

internal sealed class FakeDescarga : IDescargaArchivos
{
    public bool NoExiste { get; set; }

    public Task<Stream> DescargarAsync(string rutaArchivo, CancellationToken cancellationToken) =>
        NoExiste ? throw new ArchivoNoEncontradoException("no existe") : Task.FromResult<Stream>(new MemoryStream([1]));
}

internal sealed class FakeLector : ILectorExcel
{
    public List<FilaCruda> Filas { get; } = [];

    public bool FormatoInvalido { get; set; }

    public async IAsyncEnumerable<FilaCruda> LeerAsync(Stream archivo, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await Task.Yield();
        if (FormatoInvalido)
        {
            throw new FormatoExcelInvalidoException("Faltan columnas obligatorias: CodigoProducto.");
        }

        foreach (var fila in Filas)
        {
            yield return fila;
        }
    }
}

internal sealed class FakeReserva : IReservaPeriodos
{
    public ResultadoReserva Respuesta { get; set; } = ResultadoReserva.Reservado;

    public List<string> Pedidos { get; } = [];

    public bool Confirmada { get; private set; }

    public bool Liberada { get; private set; }

    public Task<ResultadoReserva> ReservarAsync(long idCarga, IReadOnlyCollection<string> periodos, CancellationToken cancellationToken)
    {
        Pedidos.AddRange(periodos);
        return Task.FromResult(Respuesta);
    }

    public Task ConfirmarAsync(long idCarga, CancellationToken cancellationToken)
    {
        Confirmada = true;
        return Task.CompletedTask;
    }

    public Task LiberarAsync(long idCarga, CancellationToken cancellationToken)
    {
        Liberada = true;
        return Task.CompletedTask;
    }
}

internal sealed class FakeStaging : IStagingFilas, IConsolidador
{
    public List<ProductoFila> Validas { get; } = [];

    public List<ResultadoFila.Invalida> Invalidas { get; } = [];

    public int Vacias { get; private set; }

    public bool SoloAuditoria { get; private set; }

    public bool Consolidada { get; private set; }

    public Task GuardarAsync(long idCarga, string usuario, IReadOnlyList<ProductoFila> validas, IReadOnlyList<ResultadoFila.Invalida> invalidas, int vacias, CancellationToken cancellationToken)
    {
        Validas.AddRange(validas);
        Invalidas.AddRange(invalidas);
        Vacias = vacias;
        return Task.CompletedTask;
    }

    public Task GuardarAuditoriaAsync(long idCarga, string usuario, int validas, IReadOnlyList<ResultadoFila.Invalida> invalidas, int vacias, CancellationToken cancellationToken)
    {
        SoloAuditoria = true;
        Invalidas.AddRange(invalidas);
        Vacias = vacias;
        return Task.CompletedTask;
    }

    public Task<ResultadoConsolidacion> ConsolidarAsync(long idCarga, CancellationToken cancellationToken)
    {
        Consolidada = true;
        return Task.FromResult(new ResultadoConsolidacion(Validas.Count, 0));
    }
}

internal sealed class FakeFinalizacion : IPublicadorFinalizacion
{
    public List<MessageEnvelope<CargaFinalizadaMensaje>> Publicados { get; } = [];

    public Task PublicarAsync(MessageEnvelope<CargaFinalizadaMensaje> mensaje, CancellationToken cancellationToken)
    {
        Publicados.Add(mensaje);
        return Task.CompletedTask;
    }
}

internal sealed class FakeTrazabilidad : ITrazabilidadCarga
{
    public List<EstadoCarga> Estados { get; } = [];

    public Task<Result> TransicionarAsync(long idCarga, EstadoCarga nuevo, string origen, string? detalle, CancellationToken cancellationToken)
    {
        Estados.Add(nuevo);
        return Task.FromResult(Result.Success());
    }
}
