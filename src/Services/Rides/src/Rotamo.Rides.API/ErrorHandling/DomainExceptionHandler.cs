using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Rotamo.Rides.Domain.Exceptions;

namespace Rotamo.Rides.API.ErrorHandling;

/// <summary>Turns the domain exceptions into ProblemDetails responses: not found is 404 and a refused rule is 409.</summary>
/// <param name="problemDetails">Writes the response body.</param>
internal sealed class DomainExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        int? status = exception switch
        {
            EntityNotFoundException => StatusCodes.Status404NotFound,
            BusinessException => StatusCodes.Status409Conflict,
            _ => null,
        };

        if (status is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = status.Value;

        // The status code stands even when the client does not accept a ProblemDetails body.
        await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails { Status = status, Detail = exception.Message },
        }).ConfigureAwait(false);

        return true;
    }
}
