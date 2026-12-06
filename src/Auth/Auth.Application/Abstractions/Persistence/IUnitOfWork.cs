namespace Auth.Application.Abstractions.Persistence;

/// <summary>
/// Confirma en una sola transacción todo lo que el caso de uso dejó pendiente.
/// Lanza <see cref="ConcurrencyConflictException"/> si otra operación ganó la carrera.
/// </summary>
public interface IUnitOfWork
{
    Task GuardarAsync(CancellationToken cancellationToken);
}
