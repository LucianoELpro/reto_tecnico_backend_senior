namespace CargaMasiva.Application.Abstractions.Archivos;

/// <summary>
/// Error PERMANENTE: el archivo está mal formado. Reintentar no lo arregla,
/// así que la carga va directo a Fallida (sin pasar por la cola de reintentos).
/// </summary>
public sealed class FormatoExcelInvalidoException : Exception
{
    public FormatoExcelInvalidoException()
    {
    }

    public FormatoExcelInvalidoException(string message)
        : base(message)
    {
    }

    public FormatoExcelInvalidoException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
