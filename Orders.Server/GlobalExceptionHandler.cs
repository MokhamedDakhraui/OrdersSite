using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Orders.Server.Infrastructure.Exceptions;

namespace Orders.Server;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "An unhandled exception occurred.");

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred.",
            Detail = "Please try again later. If the issue persists, contact support.",
            Instance = httpContext.Request.Path
        };

        switch (exception)
        {
            case ArgumentException argEx:
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Invalid request parameter.";
                problemDetails.Detail = argEx.Message;
                break;

            case DuplicateFileNameException duplicateException:
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Duplicate attached file names.";
                problemDetails.Detail = duplicateException.Message;
                break;

            case OrderFilesNotFoundException orderFilesNotFoundException:
                problemDetails.Status = StatusCodes.Status404NotFound;
                problemDetails.Title = "One or more files are not found.";
                problemDetails.Extensions.Add("missingFiles", orderFilesNotFoundException.MissingFileIds);
                break;
        }

        httpContext.Response.StatusCode = problemDetails.Status.Value;
        httpContext.Response.ContentType = "application/problem+json";
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}