namespace CargaMasiva.Application.Abstractions.Archivos;

public interface IDescargaArchivos
{
    Task<Stream> DescargarAsync(string rutaArchivo, CancellationToken cancellationToken);
}
