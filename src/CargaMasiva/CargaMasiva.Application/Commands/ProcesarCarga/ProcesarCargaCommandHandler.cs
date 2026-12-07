using System.Globalization;
using BuildingBlocks.Application.Abstractions.Cqrs;
using BuildingBlocks.Application.Abstractions.Messaging;
using BuildingBlocks.Application.Results;
using CargaMasiva.Application.Abstractions.Archivos;
using CargaMasiva.Application.Abstractions.Persistence;
using CargaMasiva.Application.Abstractions.Trazabilidad;
using CargaMasiva.Application.Common;
using CargaMasiva.Domain.Cargas;
using CargaMasiva.Domain.Filas;

namespace CargaMasiva.Application.Commands.ProcesarCarga;

public sealed class ProcesarCargaCommandHandler(
    ITrazabilidadCarga trazabilidad,
    IDescargaArchivos descarga,
    ILectorExcel lector,
    IReservaPeriodos reserva,
    IStagingFilas staging,
    IConsolidador consolidador,
    IPublicadorFinalizacion finalizacion,
    TimeProvider timeProvider) : ICommandHandler<ProcesarCargaCommand, ResultadoProceso>
{
    public async Task<Result<ResultadoProceso>> HandleAsync(ProcesarCargaCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var enProceso = await TransicionarAsync(command, EstadoCarga.EnProceso, null, cancellationToken).ConfigureAwait(false);
        if (enProceso.Error == CargaErrors.CargaNoEncontrada)
        {
            return CargaErrors.CargaNoEncontrada;
        }

        LecturaArchivo lectura;
        try
        {
            lectura = await LeerAsync(command, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is FormatoExcelInvalidoException or ArchivoNoEncontradoException)
        {
            return await TerminarAsync(command, ResultadoProceso.Fallida, ex.Message, cancellationToken).ConfigureAwait(false);
        }

        var periodos = lectura.Validas.Select(v => v.Periodo.Valor).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
        var resultadoReserva = await reserva.ReservarAsync(command.IdCarga, periodos, cancellationToken).ConfigureAwait(false);
        if (resultadoReserva is not ResultadoReserva.Reservado)
        {
            await staging.GuardarAuditoriaAsync(command.IdCarga, command.Usuario, lectura.Validas.Count, lectura.Invalidas, lectura.Vacias, cancellationToken)
                .ConfigureAwait(false);
            var (resultado, motivo) = resultadoReserva == ResultadoReserva.Rechazada
                ? (ResultadoProceso.Rechazada, $"Algún periodo ya fue cargado antes: {string.Join(", ", periodos)}.")
                : (ResultadoProceso.Bloqueada, $"Otra carga está procesando alguno de estos periodos: {string.Join(", ", periodos)}.");
            return await TerminarAsync(command, resultado, motivo, cancellationToken).ConfigureAwait(false);
        }

        await staging.GuardarAsync(command.IdCarga, command.Usuario, lectura.Validas, lectura.Invalidas, lectura.Vacias, cancellationToken).ConfigureAwait(false);
        var consolidacion = await consolidador.ConsolidarAsync(command.IdCarga, cancellationToken).ConfigureAwait(false);
        var detalle = string.Create(
            CultureInfo.InvariantCulture,
            $"{consolidacion.Insertadas} insertados, {consolidacion.Existentes} existentes, {lectura.Invalidas.Count} inválidos, {lectura.Vacias} vacíos.");
        await TransicionarAsync(command, EstadoCarga.Cargado, detalle, cancellationToken).ConfigureAwait(false);

        await reserva.ConfirmarAsync(command.IdCarga, cancellationToken).ConfigureAwait(false);
        return await TerminarAsync(command, ResultadoProceso.Finalizado, detalle, cancellationToken).ConfigureAwait(false);
    }

    private async Task<LecturaArchivo> LeerAsync(ProcesarCargaCommand command, CancellationToken cancellationToken)
    {
        var archivo = await descarga.DescargarAsync(command.RutaArchivo, cancellationToken).ConfigureAwait(false);
        await using (archivo.ConfigureAwait(false))
        {
            var lectura = new LecturaArchivo();
            await foreach (var fila in lector.LeerAsync(archivo, cancellationToken).ConfigureAwait(false))
            {
                switch (ProcesadorFila.Procesar(fila))
                {
                    case ResultadoFila.Valida v:
                        lectura.Validas.Add(v.Producto);
                        break;
                    case ResultadoFila.Invalida i:
                        lectura.Invalidas.Add(i);
                        break;
                    default:
                        lectura.Vacias++;
                        break;
                }
            }

            return lectura;
        }
    }

    private async Task<Result<ResultadoProceso>> TerminarAsync(
        ProcesarCargaCommand command, ResultadoProceso resultado, string detalle, CancellationToken cancellationToken)
    {
        if (resultado == ResultadoProceso.Fallida)
        {
            await reserva.LiberarAsync(command.IdCarga, cancellationToken).ConfigureAwait(false);
        }

        var estado = Enum.Parse<EstadoCarga>(resultado.ToString());
        await TransicionarAsync(command, estado, detalle, cancellationToken).ConfigureAwait(false);

        // Primero el estado final y después el aviso: Notificaciones siempre encuentra la carga ya terminada. Lucho
        await finalizacion.PublicarAsync(
            new MessageEnvelope<CargaFinalizadaMensaje>(
                IdMensaje.Para(CargaFinalizadaMensaje.RoutingKey, command.IdCarga),
                command.CorrelationId,
                CargaFinalizadaMensaje.RoutingKey,
                timeProvider.GetUtcNow(),
                new CargaFinalizadaMensaje(command.IdCarga, command.Usuario, timeProvider.GetUtcNow(), resultado.ToString(), detalle)),
            cancellationToken).ConfigureAwait(false);

        return Result<ResultadoProceso>.Success(resultado);
    }

    private Task<Result> TransicionarAsync(ProcesarCargaCommand command, EstadoCarga estado, string? detalle, CancellationToken cancellationToken) =>
        trazabilidad.TransicionarAsync(command.IdCarga, estado, OrigenesCarga.CargaMasiva, detalle, cancellationToken);

    private sealed class LecturaArchivo
    {
        public List<ProductoFila> Validas { get; } = [];

        public List<ResultadoFila.Invalida> Invalidas { get; } = [];

        public int Vacias { get; set; }
    }
}
