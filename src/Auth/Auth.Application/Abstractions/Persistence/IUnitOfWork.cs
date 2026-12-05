namespace Auth.Application.Abstractions.Persistence;

/// <summary>Confirma en una sola transacción todo lo que el caso de uso dejó pendiente.</summary>
public interface IUnitOfWork
{
    Task GuardarAsync(CancellationToken cancellationToken);
}
