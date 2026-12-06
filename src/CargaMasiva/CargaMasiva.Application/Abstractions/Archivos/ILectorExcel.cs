using CargaMasiva.Domain.Filas;

namespace CargaMasiva.Application.Abstractions.Archivos;

/// <summary>
/// "Necesito leer las filas de un Excel". Lo que necesita la aplicación; cómo se cumple (ExcelDataReader)
/// vive en infraestructura. Lee en flujo: fila a fila, sin cargar todo el archivo en memoria.
/// </summary>
public interface ILectorExcel
{
    /// <exception cref="FormatoExcelInvalidoException">No es un Excel o le falta una columna obligatoria.</exception>
    IAsyncEnumerable<FilaCruda> LeerAsync(Stream archivo, CancellationToken cancellationToken);
}
