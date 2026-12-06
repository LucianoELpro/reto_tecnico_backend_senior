using CargaMasiva.Domain.Filas;

namespace CargaMasiva.Application.Abstractions.Persistence;

/// <summary>Guarda el resultado de leer el archivo, antes de consolidar.</summary>
public interface IStagingFilas
{
    /// <summary>
    /// Válidas al staging, inválidas a registro_fallido y los totales al resumen.
    /// Idempotente: si la carga ya se consolidó, no hace nada.
    /// </summary>
    Task GuardarAsync(long idCarga, string usuario, IReadOnlyList<ProductoFila> validas, IReadOnlyList<ResultadoFila.Invalida> invalidas, int vacias, CancellationToken cancellationToken);

    /// <summary>Carga rechazada o bloqueada: solo se auditan las inválidas y los totales (nada va a producto).</summary>
    Task GuardarAuditoriaAsync(long idCarga, string usuario, int validas, IReadOnlyList<ResultadoFila.Invalida> invalidas, int vacias, CancellationToken cancellationToken);
}
