using ClosedXML.Excel;

namespace CargaMasiva.Tests.Infrastructure;

/// <summary>Crea Excel pequeños en memoria para las pruebas: más claro que guardar binarios en el repo.</summary>
internal static class ExcelDePrueba
{
    public static MemoryStream Crear(string[] encabezados, params object?[][] filas)
    {
        using var libro = new XLWorkbook();
        var hoja = libro.AddWorksheet("Hoja1");
        for (var c = 0; c < encabezados.Length; c++)
        {
            hoja.Cell(1, c + 1).Value = encabezados[c];
        }

        for (var f = 0; f < filas.Length; f++)
        {
            for (var c = 0; c < filas[f].Length; c++)
            {
                hoja.Cell(f + 2, c + 1).Value = filas[f][c] switch
                {
                    null => Blank.Value,
                    string s => s,
                    double d => d,
                    int i => i,
                    var otro => otro.ToString(),
                };
            }
        }

        var memoria = new MemoryStream();
        libro.SaveAs(memoria);
        memoria.Position = 0;
        return memoria;
    }
}
