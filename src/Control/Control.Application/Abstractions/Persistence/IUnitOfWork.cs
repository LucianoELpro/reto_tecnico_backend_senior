namespace Control.Application.Abstractions.Persistence;

public interface IUnitOfWork
{
    Task GuardarAsync(CancellationToken cancellationToken);
}
