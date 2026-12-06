using Control.Application.Abstractions.Persistence;
using Control.Domain.Cargas;

namespace Control.Infrastructure.Persistence.Repositories;

internal sealed class CargaRepository(ControlDbContext db) : ICargaRepository
{
    public void Agregar(CargaArchivo carga) => db.Cargas.Add(carga);
}
