using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using CargaMasiva.Application.Abstractions.Archivos;
using CargaMasiva.Domain.Filas;
using ExcelDataReader;
using ExcelDataReader.Exceptions;

namespace CargaMasiva.Infrastructure.Excel;

/// <summary>
/// Adaptador sobre ExcelDataReader. Las columnas se buscan POR NOMBRE (sin importar mayúsculas, espacios ni orden),
/// y cada celda se entrega como texto: limpiar y validar es trabajo del dominio, no del lector.
/// </summary>
internal sealed class ExcelDataReaderLector : ILectorExcel
{
    private const string ColPeriodo = "periodo";
    private const string ColCodigo = "codigoproducto";
    private const string ColNombre = "nombreproducto";
    private const string ColPrecio = "precio";

    // ExcelDataReader usa codificaciones antiguas (Windows-1252) en algunos archivos: hay que registrarlas una vez.
    static ExcelDataReaderLector() => Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

    public async IAsyncEnumerable<FilaCruda> LeerAsync(Stream archivo, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(archivo);
        await Task.Yield();

        using var lector = Abrir(archivo);
        var columnas = LeerEncabezados(lector);

        var numeroFila = 1;
        while (Leer(lector))
        {
            cancellationToken.ThrowIfCancellationRequested();
            numeroFila++;
            yield return new FilaCruda(
                numeroFila,
                Celda(lector, columnas, ColPeriodo, esPeriodo: true),
                Celda(lector, columnas, ColCodigo),
                Celda(lector, columnas, ColNombre),
                Celda(lector, columnas, ColPrecio));
        }
    }

    private static IExcelDataReader Abrir(Stream archivo)
    {
        try
        {
            return ExcelReaderFactory.CreateOpenXmlReader(archivo);
        }
        catch (Exception ex) when (ex is HeaderException or InvalidDataException or ExcelReaderException or IOException)
        {
            throw new FormatoExcelInvalidoException("El archivo no es un Excel (.xlsx) válido.", ex);
        }
    }

    private static bool Leer(IExcelDataReader lector)
    {
        try
        {
            return lector.Read();
        }
        catch (Exception ex) when (ex is InvalidDataException or ExcelReaderException or System.Xml.XmlException)
        {
            throw new FormatoExcelInvalidoException("El Excel está dañado y no se pudo leer completo.", ex);
        }
    }

    private static Dictionary<string, int> LeerEncabezados(IExcelDataReader lector)
    {
        if (!Leer(lector))
        {
            throw new FormatoExcelInvalidoException("El Excel está vacío: no tiene fila de encabezados.");
        }

        var columnas = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var i = 0; i < lector.FieldCount; i++)
        {
            var nombre = Normalizar(Convert.ToString(lector.GetValue(i), CultureInfo.InvariantCulture));
            if (nombre.Length > 0)
            {
                columnas.TryAdd(nombre, i);
            }
        }

        var faltantes = new[] { ColPeriodo, ColCodigo }.Where(c => !columnas.ContainsKey(c)).ToList();
        if (faltantes.Count > 0)
        {
            throw new FormatoExcelInvalidoException(
                $"Faltan columnas obligatorias: {string.Join(", ", faltantes.Select(f => f == ColPeriodo ? "Periodo" : "CodigoProducto"))}.");
        }

        return columnas;
    }

    private static string? Celda(IExcelDataReader lector, Dictionary<string, int> columnas, string columna, bool esPeriodo = false)
    {
        if (!columnas.TryGetValue(columna, out var indice) || indice >= lector.FieldCount)
        {
            return null;
        }

        return lector.GetValue(indice) switch
        {
            null => null,
            string texto => texto,
            double numero => numero.ToString("0.############", CultureInfo.InvariantCulture),
            // Si Excel convirtió "2025-03" en fecha, se devuelve como periodo.
            DateTime fecha when esPeriodo => fecha.ToString("yyyy-MM", CultureInfo.InvariantCulture),
            DateTime fecha => fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            var otro => Convert.ToString(otro, CultureInfo.InvariantCulture),
        };
    }

    private static string Normalizar(string? texto) =>
        (texto ?? string.Empty).Replace(" ", string.Empty, StringComparison.Ordinal).Replace("_", string.Empty, StringComparison.Ordinal)
#pragma warning disable CA1308 // Se normaliza para comparar nombres de columna, no para mostrar.
            .Trim().ToLowerInvariant();
#pragma warning restore CA1308
}
