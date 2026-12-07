namespace CargaMasiva.Application.Abstractions.Archivos;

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
