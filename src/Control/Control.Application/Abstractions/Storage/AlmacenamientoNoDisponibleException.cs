namespace Control.Application.Abstractions.Storage;

public sealed class AlmacenamientoNoDisponibleException : Exception
{
    public AlmacenamientoNoDisponibleException()
    {
    }

    public AlmacenamientoNoDisponibleException(string message)
        : base(message)
    {
    }

    public AlmacenamientoNoDisponibleException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
