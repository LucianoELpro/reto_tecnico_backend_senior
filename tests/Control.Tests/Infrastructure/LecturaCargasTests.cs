using Control.Infrastructure.Persistence.Lectura;
using Npgsql;

namespace Control.Tests.Infrastructure;

public sealed class LecturaCargasTests(ControlDb db)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ListarCargas_SoloDevuelveLasDelUsuario()
    {
        var mia1 = await db.CrearCargaAsync("ana@reto.local", "uno.xlsx");
        var mia2 = await db.CrearCargaAsync("ana@reto.local", "dos.xlsx");
        await db.CrearCargaAsync("otro@reto.local", "ajeno.xlsx");
        await using var dataSource = NpgsqlDataSource.Create(db.CadenaControl);
        var lectura = new LecturaCargasDapper(dataSource);

        var pagina = await lectura.ListarAsync("ana@reto.local", 1, 20, Ct);

        pagina.Total.ShouldBe(2);
        pagina.Items.Select(c => c.IdCarga).ShouldBe([mia2, mia1]);
    }

    [Fact]
    public async Task ObtenerCarga_DeOtroUsuario_DevuelveNulo()
    {
        var ajena = await db.CrearCargaAsync("dueno@reto.local");
        await using var dataSource = NpgsqlDataSource.Create(db.CadenaControl);

        (await new LecturaCargasDapper(dataSource).ObtenerAsync(ajena, "intruso@reto.local", Ct)).ShouldBeNull();
    }

    [Fact]
    public async Task ObtenerCarga_Propia_TraeElHistorial()
    {
        var id = await db.CrearCargaAsync("hist@reto.local");
        await using (var conexion = new NpgsqlConnection(db.CadenaControl))
        {
            await conexion.OpenAsync(Ct);
            await using var cmd = new NpgsqlCommand("CALL control.sp_transicionar_estado(@id, 'EnProceso', 'pruebas', NULL, NULL)", conexion);
            cmd.Parameters.AddWithValue("id", id);
            await cmd.ExecuteNonQueryAsync(Ct);
        }

        await using var dataSource = NpgsqlDataSource.Create(db.CadenaControl);
        var detalle = await new LecturaCargasDapper(dataSource).ObtenerAsync(id, "hist@reto.local", Ct);

        detalle.ShouldNotBeNull();
        detalle.Estado.ShouldBe("EnProceso");
        detalle.Historial.ShouldHaveSingleItem().EstadoNuevo.ShouldBe("EnProceso");
    }
}
