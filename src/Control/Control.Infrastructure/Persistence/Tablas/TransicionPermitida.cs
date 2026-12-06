namespace Control.Infrastructure.Persistence.Tablas;

/// <summary>Fila de control.transicion_permitida: "desde este estado se puede pasar a este otro".</summary>
internal sealed record TransicionPermitida(string Desde, string Hacia);
