using Control.Application.Common;

namespace Control.Application.Abstractions.Persistence;

/// <summary>Lado de lectura (CQRS): consultas directas, sin pasar por el modelo de dominio.</summary>
public interface ILecturaCargas
{
    Task<Paginado<CargaResumenDto>> ListarAsync(string usuario, int pagina, int tamano, CancellationToken cancellationToken);

    /// <summary>Nulo si la carga no existe o es de otro usuario (desde fuera no se distinguen).</summary>
    Task<CargaDetalleDto?> ObtenerAsync(long idCarga, string usuario, CancellationToken cancellationToken);
}
