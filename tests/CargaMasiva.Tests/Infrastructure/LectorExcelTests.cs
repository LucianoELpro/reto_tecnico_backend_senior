using CargaMasiva.Application.Abstractions.Archivos;
using CargaMasiva.Domain.Filas;
using CargaMasiva.Infrastructure.Excel;
using TestSupport;

namespace CargaMasiva.Tests.Infrastructure;

public sealed class LectorExcelTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<List<FilaCruda>> LeerAsync(Stream archivo)
    {
        var filas = new List<FilaCruda>();
        await foreach (var fila in new ExcelDataReaderLector().LeerAsync(archivo, Ct))
        {
            filas.Add(fila);
        }

        return filas;
    }

    [Fact]
    public async Task Leer_ArchivoDelReto_Devuelve200FilasYTresPeriodos()
    {
        await using var archivo = File.OpenRead(Repositorio.Ruta("samples/carga_masiva_productos.xlsx"));

        var filas = await LeerAsync(archivo);

        filas.Count.ShouldBe(200);
        filas.Select(f => f.Periodo).Distinct().Count().ShouldBe(3);
        filas[0].ShouldBe(new FilaCruda(2, "2025-03", "P0117", "Producto P0117", "418.27"));
    }

    [Fact]
    public async Task Leer_ColumnasEnOtroOrdenYMayusculas_LeeIgual()
    {
        await using var archivo = ExcelDePrueba.Crear(
            ["PRECIO", " nombre producto ", "Extra", "codigoproducto", "PERIODO"],
            [12.5, "Leche", "x", "p001", "2025-01"]);

        var fila = (await LeerAsync(archivo)).ShouldHaveSingleItem();

        fila.ShouldBe(new FilaCruda(2, "2025-01", "p001", "Leche", "12.5"));
    }

    [Fact]
    public async Task Leer_SinColumnaCodigoProducto_LanzaFormatoInvalido()
    {
        await using var archivo = ExcelDePrueba.Crear(["Periodo", "NombreProducto", "Precio"], ["2025-01", "Leche", 1]);

        var error = await Should.ThrowAsync<FormatoExcelInvalidoException>(() => LeerAsync(archivo));

        error.Message.ShouldContain("CodigoProducto");
    }

    [Fact]
    public async Task Leer_SoloEncabezados_DevuelveCeroFilas()
    {
        await using var archivo = ExcelDePrueba.Crear(["Periodo", "CodigoProducto", "NombreProducto", "Precio"]);

        (await LeerAsync(archivo)).ShouldBeEmpty();
    }

    [Fact]
    public async Task Leer_NoEsExcel_LanzaFormatoInvalido()
    {
        await using var archivo = new MemoryStream("PK\u0003\u0004no es un zip de verdad"u8.ToArray());

        await Should.ThrowAsync<FormatoExcelInvalidoException>(() => LeerAsync(archivo));
    }

    [Fact]
    public async Task Leer_SinColumnasOpcionales_DevuelveNulos()
    {
        await using var archivo = ExcelDePrueba.Crear(["Periodo", "CodigoProducto"], ["2025-01", "P1"]);

        (await LeerAsync(archivo)).ShouldHaveSingleItem().ShouldBe(new FilaCruda(2, "2025-01", "P1", null, null));
    }
}
