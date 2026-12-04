using BuildingBlocks.Application.Abstractions.Correlation;

namespace BuildingBlocks.Web.Correlation;

/// <summary>Implementación por petición (scoped). Solo el middleware la escribe.</summary>
internal sealed class CorrelationContext : ICorrelationContext
{
    public string CorrelationId { get; set; } = string.Empty;
}
