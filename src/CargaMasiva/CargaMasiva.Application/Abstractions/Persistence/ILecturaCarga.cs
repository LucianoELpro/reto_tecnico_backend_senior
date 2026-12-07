using CargaMasiva.Application.Common;

namespace CargaMasiva.Application.Abstractions.Persistence;

public interface ILecturaCarga
{
    Task<ResumenDto?> ObtenerResumenAsync(long idCarga, string usuario, CancellationToken cancellationToken);

    Task<Paginado<RegistroDto>?> ListarRegistrosAsync(long idCarga, string usuario, int pagina, int tamano, CancellationToken cancellationToken);

    Task<Paginado<FallidoDto>?> ListarFallidosAsync(long idCarga, string usuario, int pagina, int tamano, CancellationToken cancellationToken);
}
