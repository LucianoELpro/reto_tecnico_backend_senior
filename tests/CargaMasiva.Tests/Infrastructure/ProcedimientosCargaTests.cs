using Dapper;
using Npgsql;

namespace CargaMasiva.Tests.Infrastructure;

public sealed class ProcedimientosCargaTests(CargaDb db)
{
    // Cada prueba usa periodos propios (año distinto) para no chocar con las demás.
    private static int _anio = 2000;

    private static string[] Periodos(params int[] meses)
    {
        var anio = Interlocked.Increment(ref _anio);
        return [.. meses.Select(m => $"{anio}-{m:00}")];
    }

    private Task<string> ReservarAsync(long idCarga, string[] periodos) =>
        db.ConConexionAsync(c => c.QuerySingleAsync<string>(
            "CALL carga.sp_reservar_periodos(@idCarga, @periodos, NULL)", new { idCarga, periodos }));

    private Task<int> ConfirmarAsync(long idCarga) =>
        db.ConConexionAsync(c => c.ExecuteAsync("CALL carga.sp_confirmar_periodos(@idCarga)", new { idCarga }));

    private Task<(int Insertadas, int Existentes)> ConsolidarAsync(long idCarga) =>
        db.ConConexionAsync(c => c.QuerySingleAsync<(int, int)>(
            "CALL carga.sp_consolidar_carga(@idCarga, NULL, NULL)", new { idCarga }));

    [Fact]
    public async Task Reservar_PeriodosLibres_DevuelveReservado()
    {
        var id = CargaDb.NuevoIdCarga();

        (await ReservarAsync(id, Periodos(1, 2, 3))).ShouldBe("RESERVADO");
        (await ReservarAsync(id, Periodos(1, 2, 3))).ShouldBe("RESERVADO");
    }

    [Fact]
    public async Task Reservar_PeriodoConfirmado_DevuelveRechazadaYNoReservaNinguno()
    {
        var periodos = Periodos(1, 2);
        var primera = CargaDb.NuevoIdCarga();
        await ReservarAsync(primera, [periodos[0]]);
        await ConfirmarAsync(primera);

        var segunda = CargaDb.NuevoIdCarga();
        (await ReservarAsync(segunda, periodos)).ShouldBe("RECHAZADA");

        (await db.ConConexionAsync(c => c.ExecuteScalarAsync<long>(
            "SELECT count(*) FROM carga.carga_periodo WHERE id_carga = @segunda", new { segunda }))).ShouldBe(0);
    }

    [Fact]
    public async Task Reservar_PeriodoActivoDeOtraCarga_DevuelveBloqueada()
    {
        var periodos = Periodos(4, 5);
        await ReservarAsync(CargaDb.NuevoIdCarga(), [periodos[1]]);

        var otra = CargaDb.NuevoIdCarga();
        (await ReservarAsync(otra, periodos)).ShouldBe("BLOQUEADA");

        (await db.ConConexionAsync(c => c.ExecuteScalarAsync<long>(
            "SELECT count(*) FROM carga.carga_periodo WHERE id_carga = @otra", new { otra }))).ShouldBe(0);
    }

    [Fact]
    public async Task Reservar_LiberadoPorCargaFallida_SePuedeVolverAReservar()
    {
        var periodos = Periodos(6);
        var fallida = CargaDb.NuevoIdCarga();
        await ReservarAsync(fallida, periodos);
        await db.ConConexionAsync(c => c.ExecuteAsync("CALL carga.sp_liberar_periodos(@fallida)", new { fallida }));

        (await ReservarAsync(CargaDb.NuevoIdCarga(), periodos)).ShouldBe("RESERVADO");
    }

    [Fact]
    public async Task Reservar_DosCargasEnParalelo_SoloUnaReserva()
    {
        var periodos = Periodos(1, 2, 3);
        var invertidos = periodos.Reverse().ToArray();

        for (var vuelta = 0; vuelta < 10; vuelta++)
        {
            var a = CargaDb.NuevoIdCarga();
            var b = CargaDb.NuevoIdCarga();

            var resultados = await Task.WhenAll(
                Task.Run(() => ReservarAsync(a, periodos)),
                Task.Run(() => ReservarAsync(b, invertidos)));

            resultados.Count(r => r == "RESERVADO").ShouldBe(1, $"vuelta {vuelta}: {string.Join(", ", resultados)}");
            await db.ConConexionAsync(c => c.ExecuteAsync(
                "CALL carga.sp_liberar_periodos(@a); CALL carga.sp_liberar_periodos(@b);", new { a, b }));
        }
    }

    [Fact]
    public async Task Consolidar_CodigoYaExistente_LoReportaExistente()
    {
        var periodo = Periodos(1)[0];
        var codigo = $"EX{CargaDb.NuevoIdCarga()}";
        var primera = CargaDb.NuevoIdCarga();
        await db.StagingAsync(primera, (2, codigo, periodo));
        await ConsolidarAsync(primera);

        var segunda = CargaDb.NuevoIdCarga();
        await db.StagingAsync(segunda, (2, codigo, periodo), (3, codigo + "N", periodo));

        (await ConsolidarAsync(segunda)).ShouldBe((1, 1));
        (await db.ConConexionAsync(c => c.QuerySingleAsync<string>(
            "SELECT motivo FROM carga.registro_fallido WHERE id_carga = @segunda", new { segunda }))).ShouldBe("Existente");
    }

    [Fact]
    public async Task Consolidar_CodigoRepetidoEnElArchivo_PrimeroGana()
    {
        var periodo = Periodos(1)[0];
        var codigo = $"REP{CargaDb.NuevoIdCarga()}";
        var id = CargaDb.NuevoIdCarga();
        await db.StagingAsync(id, (5, codigo, periodo), (2, codigo, periodo), (9, codigo, periodo));

        (await ConsolidarAsync(id)).ShouldBe((1, 2));

        var filasFallidas = await db.ConConexionAsync(c => c.QueryAsync<int>(
            "SELECT numero_fila FROM carga.registro_fallido WHERE id_carga = @id ORDER BY numero_fila", new { id }));
        filasFallidas.ShouldBe([5, 9]);
    }

    [Fact]
    public async Task Consolidar_DosVeces_NoDuplica()
    {
        var periodo = Periodos(1)[0];
        var id = CargaDb.NuevoIdCarga();
        await db.StagingAsync(id, (2, $"DV{id}A", periodo), (3, $"DV{id}B", periodo));

        var primera = await ConsolidarAsync(id);
        var segunda = await ConsolidarAsync(id);

        segunda.ShouldBe(primera);
        (await db.ConConexionAsync(c => c.ExecuteScalarAsync<long>(
            "SELECT count(*) FROM carga.producto WHERE id_carga = @id", new { id }))).ShouldBe(2);
    }
}
