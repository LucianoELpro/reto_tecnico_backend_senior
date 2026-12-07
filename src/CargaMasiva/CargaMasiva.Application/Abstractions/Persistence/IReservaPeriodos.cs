namespace CargaMasiva.Application.Abstractions.Persistence;

public interface IReservaPeriodos
{
    Task<ResultadoReserva> ReservarAsync(long idCarga, IReadOnlyCollection<string> periodos, CancellationToken cancellationToken);

    Task ConfirmarAsync(long idCarga, CancellationToken cancellationToken);

    Task LiberarAsync(long idCarga, CancellationToken cancellationToken);
}

public enum ResultadoReserva
{
    Reservado,
    Rechazada,
    Bloqueada,
}
