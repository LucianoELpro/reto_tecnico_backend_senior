namespace Control.Application.Abstractions.Storage;

public interface IAlmacenamientoArchivos
{
    Task<string> SubirAsync(string ruta, Stream contenido, CancellationToken cancellationToken);
}
