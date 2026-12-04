namespace BuildingBlocks.Application.Results;

/// <summary>Resultado de una operación sin valor de retorno: éxito o un <see cref="Error"/>.</summary>
public class Result
{
    protected Result(bool isSuccess, Error? error)
    {
        if (isSuccess && error is not null)
        {
            throw new ArgumentException("Un resultado exitoso no puede llevar error.", nameof(error));
        }

        if (!isSuccess && error is null)
        {
            throw new ArgumentException("Un resultado fallido debe llevar error.", nameof(error));
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public Error? Error { get; }

    public static Result Success() => new(true, null);

    public static Result Failure(Error error) => new(false, error);
}

/// <summary>Resultado con valor. Leer <see cref="Value"/> de un fallo es un bug y lanza excepción.</summary>
public sealed class Result<T> : Result
{
    private readonly T? _value;

    private Result(T value)
        : base(true, null) => _value = value;

    private Result(Error error)
        : base(false, error)
    {
    }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException($"No se puede leer el valor de un resultado fallido ({Error!.Code}).");

    // CA1000: Result<T>.Success/Failure es la forma más legible de crear el resultado en los handlers.
#pragma warning disable CA1000
    public static Result<T> Success(T value) => new(value);

    public static new Result<T> Failure(Error error) => new(error);
#pragma warning restore CA1000

    public static implicit operator Result<T>(Error error) => Failure(error);
}
