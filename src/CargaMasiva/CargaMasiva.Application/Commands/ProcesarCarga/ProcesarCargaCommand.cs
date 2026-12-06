using BuildingBlocks.Application.Abstractions.Cqrs;
using CargaMasiva.Application.Common;

namespace CargaMasiva.Application.Commands.ProcesarCarga;

/// <param name="CorrelationId">El de la subida original: une los logs de Control, Carga y Notificaciones.</param>
public sealed record ProcesarCargaCommand(long IdCarga, string RutaArchivo, string Usuario, string CorrelationId)
    : ICommand<ResultadoProceso>;
