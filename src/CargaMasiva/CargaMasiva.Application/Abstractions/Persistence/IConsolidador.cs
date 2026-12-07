namespace CargaMasiva.Application.Abstractions.Persistence;

public interface IConsolidador
{
    Task<ResultadoConsolidacion> ConsolidarAsync(long idCarga, CancellationToken cancellationToken);
}

public sealed record ResultadoConsolidacion(int Insertadas, int Existentes);
