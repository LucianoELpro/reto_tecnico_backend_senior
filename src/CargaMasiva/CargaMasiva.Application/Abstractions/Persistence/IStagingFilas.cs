using CargaMasiva.Domain.Filas;

namespace CargaMasiva.Application.Abstractions.Persistence;

public interface IStagingFilas
{
    Task GuardarAsync(long idCarga, string usuario, IReadOnlyList<ProductoFila> validas, IReadOnlyList<ResultadoFila.Invalida> invalidas, int vacias, CancellationToken cancellationToken);

    Task GuardarAuditoriaAsync(long idCarga, string usuario, int validas, IReadOnlyList<ResultadoFila.Invalida> invalidas, int vacias, CancellationToken cancellationToken);
}
