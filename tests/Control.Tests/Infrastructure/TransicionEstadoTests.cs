using Dapper;
using Npgsql;

namespace Control.Tests.Infrastructure;

public sealed class TransicionEstadoTests(ControlDb db)
{
    private static Task<string> TransicionarAsync(string cadena, long id, string estado) =>
        Task.Run(async () =>
        {
            await using var conexion = new NpgsqlConnection(cadena);
            return await conexion.QuerySingleAsync<string>(
                "CALL control.sp_transicionar_estado(@id, @estado, 'pruebas', NULL, NULL)", new { id, estado });
        });

    [Fact]
    public async Task Transicion_PendienteAEnProceso_DevuelveOkYGuardaHistorial()
    {
        var id = await db.CrearCargaAsync();

        var resultado = await TransicionarAsync(db.CadenaControl, id, "EnProceso");

        resultado.ShouldBe("OK");
        await using var conexion = new NpgsqlConnection(db.CadenaControl);
        (await conexion.QuerySingleAsync<string>("SELECT estado FROM control.carga_archivo WHERE id = @id", new { id }))
            .ShouldBe("EnProceso");
        var historial = (await conexion.QueryAsync<(string Anterior, string Nuevo)>(
            "SELECT estado_anterior, estado_nuevo FROM control.carga_estado_historial WHERE id_carga = @id", new { id })).ToList();
        historial.ShouldHaveSingleItem().ShouldBe(("Pendiente", "EnProceso"));
    }

    [Fact]
    public async Task Transicion_PendienteANotificado_DevuelveTransicionInvalida()
    {
        var id = await db.CrearCargaAsync();

        (await TransicionarAsync(db.CadenaControl, id, "Notificado")).ShouldBe("TRANSICION_INVALIDA");
    }

    [Fact]
    public async Task Transicion_AlMismoEstado_DevuelveSinCambio()
    {
        var id = await db.CrearCargaAsync();

        (await TransicionarAsync(db.CadenaControl, id, "Pendiente")).ShouldBe("SIN_CAMBIO");
    }

    [Fact]
    public async Task Transicion_CargaInexistente_DevuelveNoExiste() =>
        (await TransicionarAsync(db.CadenaControl, long.MaxValue, "EnProceso")).ShouldBe("NO_EXISTE");

    [Fact]
    public async Task Transicion_AEstadoFinal_LlenaFechaFin()
    {
        var id = await db.CrearCargaAsync();
        await TransicionarAsync(db.CadenaControl, id, "EnProceso");

        await TransicionarAsync(db.CadenaControl, id, "Bloqueada");

        await using var conexion = new NpgsqlConnection(db.CadenaControl);
        (await conexion.QuerySingleAsync<DateTimeOffset?>("SELECT fecha_fin FROM control.carga_archivo WHERE id = @id", new { id }))
            .ShouldNotBeNull();
    }

    [Fact]
    public async Task Transicion_ComoCargaSvc_FuncionaPeroUpdateDirectoFalla()
    {
        var id = await db.CrearCargaAsync();

        (await TransicionarAsync(db.CadenaCarga, id, "EnProceso")).ShouldBe("OK");

        await using var conexion = new NpgsqlConnection(db.CadenaCarga);
        var error = await Should.ThrowAsync<PostgresException>(() =>
            conexion.ExecuteAsync("UPDATE control.carga_archivo SET estado = 'Finalizado' WHERE id = @id", new { id }));
        error.SqlState.ShouldBe(PostgresErrorCodes.InsufficientPrivilege);
    }
}
