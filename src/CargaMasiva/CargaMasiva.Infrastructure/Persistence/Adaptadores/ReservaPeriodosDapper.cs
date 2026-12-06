using CargaMasiva.Application.Abstractions.Persistence;
using Dapper;
using Npgsql;

namespace CargaMasiva.Infrastructure.Persistence.Adaptadores;

/// <summary>Llama a los procedimientos de reserva. La regla de concurrencia vive en la base de datos.</summary>
internal sealed class ReservaPeriodosDapper(NpgsqlDataSource dataSource) : IReservaPeriodos
{
    public async Task<ResultadoReserva> ReservarAsync(long idCarga, IReadOnlyCollection<string> periodos, CancellationToken cancellationToken)
    {
        var conexion = await dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using (conexion.ConfigureAwait(false))
        {
            var resultado = await conexion.QuerySingleAsync<string>(new CommandDefinition(
                "CALL carga.sp_reservar_periodos(@idCarga, @periodos, NULL)",
                new { idCarga, periodos = periodos.ToArray() },
                cancellationToken: cancellationToken)).ConfigureAwait(false);

            return resultado switch
            {
                "RESERVADO" => ResultadoReserva.Reservado,
                "RECHAZADA" => ResultadoReserva.Rechazada,
                _ => ResultadoReserva.Bloqueada,
            };
        }
    }

    public Task ConfirmarAsync(long idCarga, CancellationToken cancellationToken) =>
        LlamarAsync("CALL carga.sp_confirmar_periodos(@idCarga)", idCarga, cancellationToken);

    public Task LiberarAsync(long idCarga, CancellationToken cancellationToken) =>
        LlamarAsync("CALL carga.sp_liberar_periodos(@idCarga)", idCarga, cancellationToken);

    private async Task LlamarAsync(string sql, long idCarga, CancellationToken cancellationToken)
    {
        var conexion = await dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        await using (conexion.ConfigureAwait(false))
        {
            await conexion.ExecuteAsync(new CommandDefinition(sql, new { idCarga }, cancellationToken: cancellationToken)).ConfigureAwait(false);
        }
    }
}
