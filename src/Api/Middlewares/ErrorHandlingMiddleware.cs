namespace DeveloperStore.Api.Middlewares;

using System.Net;
using DeveloperStore.Api.Common;
using FluentValidation;

public class ErrorHandlingMiddleware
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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, type, error, detail) = MapException(exception);

        _logger.LogError(exception, "Unhandled exception: {ErrorType}", type);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new ErrorResponse
        {
            Type = type,
            Error = error,
            Detail = detail
        };

        await context.Response.WriteAsJsonAsync(response);
    }

    private static (HttpStatusCode StatusCode, string Type, string Error, string Detail) MapException(Exception exception)
    {
        return exception switch
        {
            ValidationException validationException => (
                HttpStatusCode.BadRequest,
                "ValidationError",
                "Invalid input data",
                validationException.Message),
            InvalidOperationException invalidOpException when invalidOpException.Message.Contains("not allowed to sell") => (
                HttpStatusCode.BadRequest,
                "ValidationError",
                "Invalid input data",
                invalidOpException.Message),
            ArgumentException or ArgumentNullException or FormatException or ArgumentOutOfRangeException => (
                HttpStatusCode.BadRequest,
                "ValidationError",
                "Invalid input data",
                exception.Message),
            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                "AuthenticationError",
                "Invalid authentication token",
                exception.Message),
            KeyNotFoundException => (
                HttpStatusCode.NotFound,
                "ResourceNotFound",
                "Resource not found",
                exception.Message),
            _ => (
                HttpStatusCode.InternalServerError,
                "InternalError",
                "An unexpected error occurred",
                exception.Message)
        };
    }
}


