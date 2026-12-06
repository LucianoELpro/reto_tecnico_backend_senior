using System.Net;
using CargaMasiva.Application.Abstractions.Archivos;

namespace CargaMasiva.Infrastructure.Storage;

/// <summary>
/// Descarga del filer de SeaweedFS. "seaweed://cargas/1/x.xlsx" → GET {filer}/cargas/1/x.xlsx.
/// El HttpClient trae reintentos y circuit breaker; un 404 es permanente y no se reintenta.
/// </summary>
internal sealed class SeaweedFsDescarga(HttpClient http) : IDescargaArchivos
{
    private const string Esquema = "seaweed://";

    public async Task<Stream> DescargarAsync(string rutaArchivo, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rutaArchivo);
        if (!rutaArchivo.StartsWith(Esquema, StringComparison.Ordinal))
        {
            throw new ArchivoNoEncontradoException($"Ruta de archivo no reconocida: {rutaArchivo}");
        }

        var relativa = string.Join('/', rutaArchivo[Esquema.Length..].Split('/').Select(Uri.EscapeDataString));
        using var respuesta = await http.GetAsync(new Uri(relativa, UriKind.Relative), HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            throw new ArchivoNoEncontradoException($"El archivo {rutaArchivo} no existe en el almacenamiento.");
        }

        respuesta.EnsureSuccessStatusCode();

        // En memoria (máximo 10 MB): el lector de Excel necesita poder moverse por el archivo.
        var memoria = new MemoryStream();
        await respuesta.Content.CopyToAsync(memoria, cancellationToken).ConfigureAwait(false);
        memoria.Position = 0;
        return memoria;
    }
}
