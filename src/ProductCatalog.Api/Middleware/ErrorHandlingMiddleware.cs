using System.Net;
using FluentValidation;
using ProductCatalog.Domain.Exceptions;

namespace ProductCatalog.Api.Middleware;

public sealed class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, details) = exception switch
        {
            ValidationException validationException => (HttpStatusCode.BadRequest, "Validation failed", validationException.Errors.Select(x => x.ErrorMessage).ToArray()),
            NotFoundException => (HttpStatusCode.NotFound, "Resource not found", new[] { exception.Message }),
            ConflictException => (HttpStatusCode.Conflict, "Conflict", new[] { exception.Message }),
            UnauthorizedDomainException => (HttpStatusCode.Unauthorized, "Unauthorized", new[] { exception.Message }),
            _ => (HttpStatusCode.InternalServerError, "Unexpected error", new[] { "An unexpected error occurred." })
        };

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception while processing request {Method} {Path}", context.Request.Method, context.Request.Path);
        }

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(new
        {
            type = $"https://httpstatuses.com/{(int)statusCode}",
            title,
            status = (int)statusCode,
            traceId = context.TraceIdentifier,
            errors = details
        });
    }
}
