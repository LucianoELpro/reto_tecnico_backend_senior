namespace BuildingBlocks.Application.Abstractions.Cqrs;

/// <summary>Intención de cambiar el estado del sistema. <typeparamref name="TResult"/> es lo que devuelve.</summary>
#pragma warning disable CA1040 // Interfaz marcadora a propósito: tipa el comando con su resultado.
public interface ICommand<TResult>;
#pragma warning restore CA1040
