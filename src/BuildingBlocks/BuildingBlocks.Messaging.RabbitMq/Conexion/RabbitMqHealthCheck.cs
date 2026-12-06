using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace BuildingBlocks.Messaging.RabbitMq.Conexion;

/// <summary>/health/ready falla si no se puede conectar con RabbitMQ.</summary>
internal sealed class RabbitMqHealthCheck(ConexionRabbitMq conexion) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var abierta = await conexion.ObtenerAsync(cancellationToken).ConfigureAwait(false);
            return abierta.IsOpen ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy("Conexión cerrada.");
        }
#pragma warning disable CA1031 // Un health check informa el fallo, no lo propaga.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            return HealthCheckResult.Unhealthy("Sin conexión con RabbitMQ.", ex);
        }
    }
}
