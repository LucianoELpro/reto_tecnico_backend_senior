using CargaMasiva.Application.Common;
using CargaMasiva.Domain.Filas;
using CargaMasiva.Infrastructure.Persistence.Adaptadores;
using CargaMasiva.Infrastructure.Persistence.Lectura;
using Npgsql;

namespace CargaMasiva.Tests.Infrastructure;

public sealed class StagingYLecturaTests(CargaDb db)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static ProductoFila Producto(int fila, string codigo)
    {
        Periodo.TryCrear("1999-01", out var periodo);
        return new ProductoFila(fila, periodo!, codigo, "Nombre " + codigo, 12.34m);
    }

    [Fact]
    public async Task Staging_ConsolidarYLeer_SoloElDuenoVeElResultado()
    {
        var idCarga = CargaDb.NuevoIdCarga();
        await using var dataSource = NpgsqlDataSource.Create(db.CadenaCarga);
        var staging = new StagingFilasNpgsql(dataSource);
        var invalida = new ResultadoFila.Invalida(4, "Precio no numérico: 'abc'", new FilaCruda(4, "1999-01", "X", "Y", "abc"));

        await staging.GuardarAsync(idCarga, "ana@reto.local", [Producto(2, $"S{idCarga}A"), Producto(3, $"S{idCarga}B")], [invalida], 1, Ct);
        // Repetir el staging (reintento) no duplica nada.
        await staging.GuardarAsync(idCarga, "ana@reto.local", [Producto(2, $"S{idCarga}A"), Producto(3, $"S{idCarga}B")], [invalida], 1, Ct);
        await new ConsolidadorDapper(dataSource).ConsolidarAsync(idCarga, Ct);

        var lectura = new LecturaCargaDapper(dataSource);
        var resumen = await lectura.ObtenerResumenAsync(idCarga, "ana@reto.local", Ct);
        resumen.ShouldNotBeNull();
        resumen.ShouldBe(new ResumenDto(idCarga, 4, 2, 1, 1, 2, 0));

        (await lectura.ListarRegistrosAsync(idCarga, "ana@reto.local", 1, 20, Ct))!.Total.ShouldBe(2);
        var fallido = (await lectura.ListarFallidosAsync(idCarga, "ana@reto.local", 1, 20, Ct))!.Items.ShouldHaveSingleItem();
        fallido.NumeroFila.ShouldBe(4);
        fallido.Datos.GetProperty("precio").GetString().ShouldBe("abc");

        (await lectura.ObtenerResumenAsync(idCarga, "intruso@reto.local", Ct)).ShouldBeNull();
        (await lectura.ListarRegistrosAsync(idCarga, "intruso@reto.local", 1, 20, Ct)).ShouldBeNull();
        (await lectura.ListarFallidosAsync(idCarga, "intruso@reto.local", 1, 20, Ct)).ShouldBeNull();
    }
}
