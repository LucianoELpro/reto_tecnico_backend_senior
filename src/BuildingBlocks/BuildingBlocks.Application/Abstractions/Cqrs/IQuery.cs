namespace BuildingBlocks.Application.Abstractions.Cqrs;

/// <summary>Lectura sin efectos secundarios. <typeparamref name="TResult"/> es lo que devuelve.</summary>
#pragma warning disable CA1040 // Interfaz marcadora a propósito: tipa la consulta con su resultado.
public interface IQuery<TResult>;
#pragma warning restore CA1040
