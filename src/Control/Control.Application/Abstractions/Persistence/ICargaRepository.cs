using Control.Domain.Cargas;

namespace Control.Application.Abstractions.Persistence;

public interface ICargaRepository
{
    void Agregar(CargaArchivo carga);
}
