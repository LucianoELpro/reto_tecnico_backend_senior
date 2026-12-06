using Auth.Application.Abstractions.Persistence;

namespace Auth.Tests.Fakes;

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int Guardados { get; private set; }

    /// <summary>Simula que otra petición guardó primero el mismo registro.</summary>
    public bool SimularConflicto { get; set; }

    public Task GuardarAsync(CancellationToken cancellationToken)
    {
        if (SimularConflicto)
        {
            throw new ConcurrencyConflictException();
        }

        Guardados++;
        return Task.CompletedTask;
    }
}
