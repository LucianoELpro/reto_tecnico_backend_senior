namespace CargaMasiva.Application.Abstractions.Archivos;

/// <summary>Error permanente: la ruta del mensaje no apunta a ningún archivo.</summary>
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
