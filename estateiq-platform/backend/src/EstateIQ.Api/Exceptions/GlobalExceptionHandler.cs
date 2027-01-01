using EstateIQ.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EstateIQ.Api.Exceptions;

/// <summary>
/// Produces a consistent problem-details response without exposing unexpected exception details.
/// </summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var isDomainException = exception is DomainException;
        var statusCode = isDomainException
            ? StatusCodes.Status400BadRequest
            : StatusCodes.Status500InternalServerError;

        if (isDomainException)
        {
            logger.LogWarning(exception, "A domain rule rejected the request.");
        }
        else
        {
            logger.LogError(exception, "An unhandled exception occurred while processing the request.");
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = isDomainException ? "Domain rule violation" : "An unexpected error occurred",
            Detail = isDomainException
                ? exception.Message
                : "The request could not be completed.",
            Instance = httpContext.Request.Path.Value
        };
        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
