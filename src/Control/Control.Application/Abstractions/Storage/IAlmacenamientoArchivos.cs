namespace Control.Application.Abstractions.Storage;

/// <summary>
/// "Necesito guardar un archivo". La aplicación no sabe que existe SeaweedFS:
/// cambiarlo por S3 solo toca la implementación en infraestructura.
/// </summary>
public interface IAlmacenamientoArchivos
{
    /// <summary>Sube el archivo y devuelve su ubicación (p. ej. seaweed://cargas/1/archivo.xlsx).</summary>
    /// <exception cref="AlmacenamientoNoDisponibleException">El almacenamiento no respondió tras los reintentos.</exception>
    Task<string> SubirAsync(string ruta, Stream contenido, CancellationToken cancellationToken);
}
