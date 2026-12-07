using Control.Application.Common;

namespace Control.Application.Abstractions.Persistence;

public interface ILecturaCargas
{
    Task<Paginado<CargaResumenDto>> ListarAsync(string usuario, int pagina, int tamano, CancellationToken cancellationToken);

    Task<CargaDetalleDto?> ObtenerAsync(long idCarga, string usuario, CancellationToken cancellationToken);
}
