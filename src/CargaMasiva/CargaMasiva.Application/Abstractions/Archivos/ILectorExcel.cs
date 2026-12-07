using CargaMasiva.Domain.Filas;

namespace CargaMasiva.Application.Abstractions.Archivos;

public interface ILectorExcel
{
    IAsyncEnumerable<FilaCruda> LeerAsync(Stream archivo, CancellationToken cancellationToken);
}
