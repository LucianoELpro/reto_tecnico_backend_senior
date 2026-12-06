namespace CargaMasiva.Application.Abstractions.Archivos;

public interface IDescargaArchivos
{
    /// <summary>Descarga el archivo (p. ej. seaweed://cargas/1/x.xlsx) a un stream en memoria.</summary>
    /// <exception cref="ArchivoNoEncontradoException">El archivo no existe: reintentar no sirve.</exception>
    Task<Stream> DescargarAsync(string rutaArchivo, CancellationToken cancellationToken);
}
