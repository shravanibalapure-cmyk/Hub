using Hub.Application.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hub.Api.Infrastructure;

/// <summary>Turns exceptions into RFC 7807 ProblemDetails without leaking internals.</summary>
public sealed class GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        ProblemDetails problem;
        if (exception is AppException app)
        {
            // Expected business failure: not an error in our logs.
            logger.LogInformation("{Kind}: {Message} ({Method} {Path})", app.Kind, app.Message,
                httpContext.Request.Method, httpContext.Request.Path);

            var status = app.Kind switch
            {
                ErrorKind.Validation => StatusCodes.Status400BadRequest,
                ErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorKind.Forbidden => StatusCodes.Status403Forbidden,
                ErrorKind.NotFound => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status409Conflict,
            };
            problem = app.Errors is null
                ? new ProblemDetails { Status = status, Title = app.Message }
                : new ValidationProblemDetails(app.Errors.ToDictionary(e => e.Key, e => e.Value)) { Status = status, Title = app.Message };
        }
        else if (exception is DbUpdateConcurrencyException)
        {
            logger.LogInformation("Concurrency conflict ({Method} {Path})", httpContext.Request.Method, httpContext.Request.Path);
            problem = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "The record was changed by someone else. Reload and try again.",
            };
        }
        else
        {
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
            problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred.",
            };
        }

        httpContext.Response.StatusCode = problem.Status!.Value;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
        });
    }
}
