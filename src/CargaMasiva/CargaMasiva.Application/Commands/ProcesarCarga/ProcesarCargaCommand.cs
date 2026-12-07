using BuildingBlocks.Application.Abstractions.Cqrs;
using CargaMasiva.Application.Common;

namespace CargaMasiva.Application.Commands.ProcesarCarga;

public sealed record ProcesarCargaCommand(long IdCarga, string RutaArchivo, string Usuario, string CorrelationId)
    : ICommand<ResultadoProceso>;
