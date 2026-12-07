using System.Net;
using CargaMasiva.Application.Abstractions.Archivos;

namespace CargaMasiva.Infrastructure.Storage;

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

        var memoria = new MemoryStream();
        await respuesta.Content.CopyToAsync(memoria, cancellationToken).ConfigureAwait(false);
        memoria.Position = 0;
        return memoria;
    }
}
