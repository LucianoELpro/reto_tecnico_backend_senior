namespace CargaMasiva.Application.Abstractions.Persistence;

public interface IConsolidador
{
    /// <summary>Pasa el staging a producto. Idempotente: la segunda vez devuelve los mismos totales.</summary>
    Task<ResultadoConsolidacion> ConsolidarAsync(long idCarga, CancellationToken cancellationToken);
}

public sealed record ResultadoConsolidacion(int Insertadas, int Existentes);
