namespace Control.Application.Abstractions.Persistence;

/// <summary>Guarda todo lo pendiente (cargas y mensajes del outbox) en una sola transacción.</summary>
public interface IUnitOfWork
{
    Task GuardarAsync(CancellationToken cancellationToken);
}
