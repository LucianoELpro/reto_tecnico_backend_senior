namespace BuildingBlocks.Application.Abstractions.Correlation;

public interface ICorrelationContext
{
    string CorrelationId { get; }
}
