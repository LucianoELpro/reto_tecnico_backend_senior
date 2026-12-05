using Auth.Application.Abstractions.Persistence;

namespace Auth.Tests.Fakes;

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int Guardados { get; private set; }

    public Task GuardarAsync(CancellationToken cancellationToken)
    {
        Guardados++;
        return Task.CompletedTask;
    }
}
