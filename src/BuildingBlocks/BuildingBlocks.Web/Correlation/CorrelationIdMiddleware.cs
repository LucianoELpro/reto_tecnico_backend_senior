using BuildingBlocks.Application.Abstractions.Correlation;
using Microsoft.AspNetCore.Http;
using Serilog.Context;

namespace BuildingBlocks.Web.Correlation;

/// <summary>
/// Lee <c>X-Correlation-Id</c> o genera uno nuevo, lo devuelve en la respuesta
/// y lo agrega a cada línea de log de la petición.
/// </summary>
internal sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    private const int MaxLength = 64;

    public async Task InvokeAsync(HttpContext context, ICorrelationContext correlation)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(correlation);

        var received = context.Request.Headers[CorrelationHeader.Name].ToString();
        var correlationId = IsValid(received) ? received : Guid.NewGuid().ToString("N");

        ((CorrelationContext)correlation).CorrelationId = correlationId;
        context.Response.Headers[CorrelationHeader.Name] = correlationId;

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context).ConfigureAwait(false);
        }
    }

    // El valor viene del cliente: se limita largo y caracteres para que no ensucie ni falsee los logs.
    internal static bool IsValid(string value) =>
        value.Length is > 0 and <= MaxLength
        && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.');
}
