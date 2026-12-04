-using BuildingBlocks.Application.Results;
using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Web.Results;

/// <summary>Traduce un <see cref="Result"/> a respuesta HTTP. Así ningún endpoint decide códigos a mano.</summary>
public static class ResultExtensions
{
    public static IResult ToHttpResult(this Result result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.IsSuccess ? TypedResults.NoContent() : ToProblem(result.Error!);
    }

    public static IResult ToHttpResult<T>(this Result<T> result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.IsSuccess ? TypedResults.Ok(result.Value) : ToProblem(result.Error!);
    }

    /// <summary>Para éxitos distintos de 200, p. ej. <c>r.ToHttpResult(v => TypedResults.Created(...))</c>.</summary>
    public static IResult ToHttpResult<T>(this Result<T> result, Func<T, IResult> onSuccess)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(onSuccess);
        return result.IsSuccess ? onSuccess(result.Value) : ToProblem(result.Error!);
    }

    public static int ToStatusCode(this ErrorType type) => type switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Unavailable => StatusCodes.Status503ServiceUnavailable,
        _ => StatusCodes.Status500InternalServerError,
    };

    private static IResult ToProblem(Error error)
    {
        var extensions = new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = error.Code };

        return error.Details is { Count: > 0 }
            ? TypedResults.ValidationProblem(
                errors: error.Details,
                detail: error.Message,
                title: "Datos inválidos",
                extensions: extensions)
            : TypedResults.Problem(
                statusCode: error.Type.ToStatusCode(),
                title: error.Code,
                detail: error.Message,
                extensions: extensions);
    }
}
