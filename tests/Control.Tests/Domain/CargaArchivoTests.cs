using Control.Domain.Cargas;

namespace Control.Tests.Domain;

public sealed class CargaArchivoTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 6, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Crear_DejaEstadoPendienteYFecha()
    {
        var carga = CargaArchivo.Crear("productos.xlsx", 1024, "cargador@reto.local", Ahora);

        carga.Estado.ShouldBe(EstadoCarga.Pendiente);
        carga.FechaRegistro.ShouldBe(Ahora);
        carga.FechaFin.ShouldBeNull();
        carga.RutaArchivo.ShouldBeNull();
        carga.NombreArchivo.ShouldBe("productos.xlsx");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Crear_NombreVacio_LanzaArgumentException(string nombre) =>
        Should.Throw<ArgumentException>(() => CargaArchivo.Crear(nombre, 1024, "cargador@reto.local", Ahora));

    [Fact]
    public void Crear_TamanoCero_LanzaArgumentException() =>
        Should.Throw<ArgumentOutOfRangeException>(() => CargaArchivo.Crear("a.xlsx", 0, "cargador@reto.local", Ahora));

    [Theory]
    [InlineData("../../etc/productos.xlsx")]
    [InlineData(@"C:\temp\productos.xlsx")]
    public void Crear_NombreConCarpetas_SoloGuardaElNombre(string nombre) =>
        CargaArchivo.Crear(nombre, 10, "cargador@reto.local", Ahora).NombreArchivo.ShouldBe("productos.xlsx");

    [Fact]
    public void AsignarRuta_GuardaLaRuta()
    {
        var carga = CargaArchivo.Crear("a.xlsx", 10, "cargador@reto.local", Ahora);

        carga.AsignarRuta("seaweed://cargas/1/a.xlsx");

        carga.RutaArchivo.ShouldBe("seaweed://cargas/1/a.xlsx");
    }
}
