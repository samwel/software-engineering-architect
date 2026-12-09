using ApiControllers.Api.Services.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ApiControllers.Api.Middleware;

internal sealed class ApiExceptionHandler(
    ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    private static readonly JsonSerializerOptions ProblemJsonOptions =
        new(JsonSerializerDefaults.Web);

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            ResourceNotFoundException => (
                StatusCodes.Status404NotFound,
                "Not Found",
                exception.Message),
            ResourceConflictException => (
                StatusCodes.Status409Conflict,
                "Conflict",
                exception.Message),
            AccessDeniedException => (
                StatusCodes.Status403Forbidden,
                "Forbidden",
                exception.Message),
            AuthenticationFailedException => (
                StatusCodes.Status401Unauthorized,
                "Unauthorized",
                exception.Message),
            IdentityValidationException => (
                StatusCodes.Status400BadRequest,
                "Validation failed",
                exception.Message),
            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred",
                "The request could not be completed.")
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled API exception for {Path}", httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning(
                "API request failed with {StatusCode} for {Path}: {Error}",
                statusCode,
                httpContext.Request.Path,
                exception.Message);
        }

        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/problem+json";
        if (exception is IdentityValidationException validationException)
        {
            await JsonSerializer.SerializeAsync(
                httpContext.Response.Body,
                new ValidationProblemDetails(validationException.Errors.ToDictionary(
                    pair => pair.Key,
                    pair => pair.Value))
                {
                    Status = statusCode,
                    Title = title,
                    Instance = httpContext.Request.Path
                },
                ProblemJsonOptions,
                cancellationToken);
            return true;
        }

        await JsonSerializer.SerializeAsync(
            httpContext.Response.Body,
            new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            },
            ProblemJsonOptions,
            cancellationToken);
        return true;
    }
}
