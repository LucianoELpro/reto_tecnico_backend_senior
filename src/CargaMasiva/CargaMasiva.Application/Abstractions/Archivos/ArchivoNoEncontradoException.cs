namespace CargaMasiva.Application.Abstractions.Archivos;

public sealed class ArchivoNoEncontradoException : Exception
{
    public ArchivoNoEncontradoException()
    {
    }

    public ArchivoNoEncontradoException(string message)
        : base(message)
    {
    }

    public ArchivoNoEncontradoException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
