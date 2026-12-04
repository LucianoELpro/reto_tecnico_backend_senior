namespace BuildingBlocks.Application.Abstractions.Correlation;

/// <summary>Id que acompaña a una operación de punta a punta: petición HTTP, mensajes y logs.</summary>
public interface ICorrelationContext
{
    string CorrelationId { get; }
}
