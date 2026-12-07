using BuildingBlocks.Application.Abstractions.Correlation;

namespace BuildingBlocks.Web.Correlation;

internal sealed class CorrelationContext : ICorrelationContext
{
    public string CorrelationId { get; set; } = string.Empty;
}
