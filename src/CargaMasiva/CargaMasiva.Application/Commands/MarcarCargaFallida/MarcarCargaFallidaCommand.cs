using BuildingBlocks.Application.Abstractions.Cqrs;

namespace CargaMasiva.Application.Commands.MarcarCargaFallida;

/// <summary>Se usa cuando el mensaje agotó sus reintentos: la carga no puede quedar "en proceso" para siempre.</summary>
public sealed record MarcarCargaFallidaCommand(long IdCarga, string Usuario, string Motivo, string CorrelationId) : ICommand<bool>;
