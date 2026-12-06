using CargaMasiva.Domain.Filas;

namespace CargaMasiva.Tests.Domain;

public sealed class ProcesadorFilaTests
{
    private static FilaCruda Fila(string? periodo = "2025-01", string? codigo = "P0001", string? nombre = "Producto", string? precio = "10.50") =>
        new(2, periodo, codigo, nombre, precio);

    private static ProductoFila Valida(FilaCruda fila) =>
        ProcesadorFila.Procesar(fila).ShouldBeOfType<ResultadoFila.Valida>().Producto;

    [Fact]
    public void Procesar_FilaCompleta_DevuelveValida()
    {
        var producto = Valida(Fila());

        producto.Periodo.Valor.ShouldBe("2025-01");
        producto.CodigoProducto.ShouldBe("P0001");
        producto.NombreProducto.ShouldBe("Producto");
        producto.Precio.ShouldBe(10.50m);
    }

    [Fact]
    public void Procesar_TodoVacio_DevuelveVacia() =>
        ProcesadorFila.Procesar(Fila(" ", null, "", "  ")).ShouldBeOfType<ResultadoFila.Vacia>();

    [Fact]
    public void Procesar_NombreVacio_UsaSinNombre() =>
        Valida(Fila(nombre: "  ")).NombreProducto.ShouldBe("SIN NOMBRE");

    [Fact]
    public void Procesar_PrecioVacio_UsaCero() =>
        Valida(Fila(precio: "")).Precio.ShouldBe(0m);

    [Theory]
    [InlineData("12,50", "12.50")]
    [InlineData(" 12.5 ", "12.5")]
    [InlineData("1.234,56", "1234.56")]
    [InlineData("1,234.56", "1234.56")]
    [InlineData("10.555", "10.56")]
    [InlineData("418.27", "418.27")]
    public void Procesar_PrecioConComa_LoInterpreta(string texto, string esperado) =>
        Valida(Fila(precio: texto)).Precio.ShouldBe(decimal.Parse(esperado, System.Globalization.CultureInfo.InvariantCulture));

    [Theory]
    [InlineData("abc")]
    [InlineData("12,5x")]
    public void Procesar_PrecioTexto_DevuelveInvalida(string texto) =>
        ProcesadorFila.Procesar(Fila(precio: texto)).ShouldBeOfType<ResultadoFila.Invalida>().Motivo.ShouldContain("Precio");

    [Fact]
    public void Procesar_PrecioNegativo_DevuelveInvalida() =>
        ProcesadorFila.Procesar(Fila(precio: "-3")).ShouldBeOfType<ResultadoFila.Invalida>().Motivo.ShouldContain("negativo");

    [Theory]
    [InlineData("2025-13")]
    [InlineData("2025-00")]
    [InlineData("2025/01")]
    [InlineData("25-01")]
    [InlineData("")]
    public void Procesar_PeriodoMes13_DevuelveInvalida(string periodo) =>
        ProcesadorFila.Procesar(Fila(periodo: periodo)).ShouldBeOfType<ResultadoFila.Invalida>().Motivo.ShouldContain("Periodo");

    [Fact]
    public void Procesar_CodigoVacio_DevuelveInvalida() =>
        ProcesadorFila.Procesar(Fila(codigo: " ")).ShouldBeOfType<ResultadoFila.Invalida>().Motivo.ShouldContain("CodigoProducto");

    [Fact]
    public void Procesar_CodigoConEspaciosYMinusculas_LoNormaliza() =>
        Valida(Fila(codigo: " p0117 ")).CodigoProducto.ShouldBe("P0117");

    [Fact]
    public void Procesar_Invalida_ConservaLaFilaCruda()
    {
        var cruda = Fila(precio: "abc");

        ProcesadorFila.Procesar(cruda).ShouldBeOfType<ResultadoFila.Invalida>().Cruda.ShouldBe(cruda);
    }
}
