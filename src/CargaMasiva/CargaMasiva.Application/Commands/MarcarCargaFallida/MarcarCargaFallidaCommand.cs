using BuildingBlocks.Application.Abstractions.Cqrs;

namespace CargaMasiva.Application.Commands.MarcarCargaFallida;

public sealed record MarcarCargaFallidaCommand(long IdCarga, string Usuario, string Motivo, string CorrelationId) : ICommand<bool>;
