namespace CargaMasiva.Application.Abstractions.Persistence;

/// <summary>Reserva de periodos (todo o nada). La regla de concurrencia la garantiza la base de datos.</summary>
public interface IReservaPeriodos
{
    Task<ResultadoReserva> ReservarAsync(long idCarga, IReadOnlyCollection<string> periodos, CancellationToken cancellationToken);

    /// <summary>La carga terminó bien: sus periodos quedan cargados para siempre.</summary>
    Task ConfirmarAsync(long idCarga, CancellationToken cancellationToken);

    /// <summary>La carga falló: sus periodos quedan libres para otra carga.</summary>
    Task LiberarAsync(long idCarga, CancellationToken cancellationToken);
}

public enum ResultadoReserva
{
    Reservado,
    Rechazada,
    Bloqueada,
}
