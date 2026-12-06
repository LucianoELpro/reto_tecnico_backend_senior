namespace Auth.Application.Abstractions.Persistence;

/// <summary>
/// Otra operación modificó el mismo registro entre la lectura y el guardado.
/// La lanza <see cref="IUnitOfWork.GuardarAsync"/>; el caso de uso decide qué significa.
/// </summary>
public sealed class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException()
    {
    }

    public ConcurrencyConflictException(string message)
        : base(message)
    {
    }

    public ConcurrencyConflictException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
