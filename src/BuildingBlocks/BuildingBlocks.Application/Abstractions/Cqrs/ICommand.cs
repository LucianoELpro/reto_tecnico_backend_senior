namespace BuildingBlocks.Application.Abstractions.Cqrs;

#pragma warning disable CA1040 // Interfaz marcadora a propósito: tipa el comando con su resultado. Lucho
public interface ICommand<TResult>;
#pragma warning restore CA1040
