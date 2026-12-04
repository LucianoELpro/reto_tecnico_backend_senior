using BuildingBlocks.Application.Results;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Application.Cqrs.Decorators;

/// <summary>
/// Mensajes de log compartidos por los decoradores de logging. <c>LoggerMessage</c> genera el código
/// en compilación: sin boxing ni parseo de la plantilla en cada llamada.
/// </summary>
internal static partial class RequestLog
{
    [LoggerMessage(Level = LogLevel.Information, Message = "{Request} completado en {DurationMs:0.0} ms")]
    public static partial void Completed(ILogger logger, string request, double durationMs);

    [LoggerMessage(Level = LogLevel.Warning, Message = "{Request} falló en {DurationMs:0.0} ms: {ErrorCode} ({ErrorType})")]
    public static partial void Failed(ILogger logger, string request, double durationMs, string errorCode, ErrorType errorType);

    public static void Write(ILogger logger, string request, double durationMs, Result result)
    {
        if (result.IsSuccess)
        {
            Completed(logger, request, durationMs);
        }
        else
        {
            Failed(logger, request, durationMs, result.Error!.Code, result.Error.Type);
        }
    }
}
