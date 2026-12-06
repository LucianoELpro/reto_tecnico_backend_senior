namespace Control.Application.Abstractions.Storage;

/// <summary>El almacenamiento falló aun después de los reintentos (caído, lento o con el circuito abierto).</summary>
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
