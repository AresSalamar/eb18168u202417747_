using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
namespace Repsol.ServiceStations.u202417747.Shared.Interfaces.REST;

/// <summary>Returns localized responses for unexpected API failures.</summary>
public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception,
        CancellationToken cancellationToken)
    {
        if (context.Response.HasStarted || cancellationToken.IsCancellationRequested) return false;
        logger.LogError(exception, "API request failed");
        var concurrent = exception is DbUpdateConcurrencyException;
        context.Response.StatusCode = concurrent ? 409 : 500;
        var message = concurrent ? "Concurrent operation; retry the request" : "Unexpected server error";
        await context.Response.WriteAsJsonAsync(new { message = ResponseMessages.Localize(message) }, cancellationToken);
        return true;
    }
}
