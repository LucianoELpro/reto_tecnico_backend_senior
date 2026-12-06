using Control.Application.Abstractions.Storage;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace Control.Infrastructure.Storage;

/// <summary>
/// Sube el archivo al filer de SeaweedFS con un POST multipart a la ruta destino.
/// El HttpClient ya trae la resiliencia (reintentos con espera exponencial, circuit breaker y timeouts):
/// aquí solo se traduce el fallo final a una excepción que la aplicación entiende.
/// </summary>
internal sealed class SeaweedFsAlmacenamiento(HttpClient http) : IAlmacenamientoArchivos
{
    public const string Esquema = "seaweed:/";

    public async Task<string> SubirAsync(string ruta, Stream contenido, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruta);
        ArgumentNullException.ThrowIfNull(contenido);

        // En memoria (máximo 10 MB): así cada reintento puede volver a enviar el cuerpo completo.
        using var memoria = new MemoryStream();
        await contenido.CopyToAsync(memoria, cancellationToken).ConfigureAwait(false);

        using var cuerpo = new MultipartFormDataContent();
        using var archivo = new ByteArrayContent(memoria.ToArray());
        cuerpo.Add(archivo, "file", Path.GetFileName(ruta));

        try
        {
            using var respuesta = await http.PostAsync(new Uri(ruta.TrimStart('/'), UriKind.Relative), cuerpo, cancellationToken)
                .ConfigureAwait(false);
            respuesta.EnsureSuccessStatusCode();
        }
        catch (Exception ex) when (ex is HttpRequestException or BrokenCircuitException or TimeoutRejectedException
                                   || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new AlmacenamientoNoDisponibleException("SeaweedFS no respondió.", ex);
        }

        return Esquema + ruta;
    }
}
