using System.Net;
using System.Text.Json;
using HQAudit.Shared.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace HQAudit.API.Middleware
{
    /// <summary>
    /// Global exception handling middleware that catches all unhandled exceptions
    /// and returns standardized error responses with proper HTTP status codes
    /// </summary>
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Generate correlation ID for request tracing
            var correlationId = context.Request.Headers.ContainsKey("X-Correlation-ID")
                ? context.Request.Headers["X-Correlation-ID"].ToString()
                : Guid.NewGuid().ToString();

            context.Items["CorrelationId"] = correlationId;
            context.Response.Headers.Append("X-Correlation-ID", correlationId);

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred. CorrelationId: {CorrelationId}", correlationId);
                await HandleExceptionAsync(context, ex, correlationId);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception, string correlationId)
        {
            context.Response.ContentType = "application/json";

            object response;

            switch (exception)
            {
                // Handle validation exceptions
                case FluentValidation.ValidationException validationEx:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    var errors = validationEx.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToArray()
                        );
                    response = new
                    {
                        success = false,
                        message = "Validation failed",
                        data = (object?)null,
                        errors = errors,
                        correlationId = correlationId
                    };
                    break;

                // Handle DbUpdateConcurrencyException (optimistic concurrency failures) - must come BEFORE DbUpdateException
                case DbUpdateConcurrencyException:
                    context.Response.StatusCode = StatusCodes.Status409Conflict;
                    response = new
                    {
                        success = false,
                        message = "The resource has been modified by another user. Please refresh and try again.",
                        data = (object?)null,
                        errors = (object?)null,
                        correlationId = correlationId
                    };
                    break;

                // Handle DbUpdateException (database constraint violations, etc.)
                case DbUpdateException dbEx:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    var innerException = dbEx.InnerException?.Message ?? dbEx.Message;
                    response = new
                    {
                        success = false,
                        message = "Database operation failed. " + ExtractDbErrorMessage(innerException),
                        data = (object?)null,
                        errors = (object?)null,
                        correlationId = correlationId
                    };
                    break;

                // Handle KeyNotFoundException (entity not found)
                case KeyNotFoundException:
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    response = new
                    {
                        success = false,
                        message = "The requested resource was not found.",
                        data = (object?)null,
                        errors = (object?)null,
                        correlationId = correlationId
                    };
                    break;

                // Handle ArgumentException (invalid arguments)
                case ArgumentException argEx:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    response = new
                    {
                        success = false,
                        message = argEx.Message,
                        data = (object?)null,
                        errors = (object?)null,
                        correlationId = correlationId
                    };
                    break;

                // Handle UnauthorizedAccessException
                case UnauthorizedAccessException:
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    response = new
                    {
                        success = false,
                        message = "You are not authorized to perform this action.",
                        data = (object?)null,
                        errors = (object?)null,
                        correlationId = correlationId
                    };
                    break;

                // Handle InvalidOperationException (general) - must come after DbUpdateException cases
                case InvalidOperationException ioEx:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    response = new
                    {
                        success = false,
                        message = ioEx.Message,
                        data = (object?)null,
                        errors = (object?)null,
                        correlationId = correlationId
                    };
                    break;

                // Default: Internal server error
                default:
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    response = new
                    {
                        success = false,
                        message = "An unexpected error occurred. Please contact support.",
                        data = (object?)null,
                        errors = (object?)null,
                        correlationId = correlationId
                    };
                    break;
            }

            return context.Response.WriteAsJsonAsync(response);
        }

        /// <summary>
        /// Extracts user-friendly error message from database exception messages
        /// </summary>
        private static string ExtractDbErrorMessage(string dbMessage)
        {
            if (string.IsNullOrEmpty(dbMessage))
                return "Please check your input and try again.";

            // Extract specific constraint violations
            if (dbMessage.Contains("UNIQUE constraint failed", StringComparison.OrdinalIgnoreCase) ||
                dbMessage.Contains("duplicate key", StringComparison.OrdinalIgnoreCase))
                return "This value already exists. Please use a unique value.";

            if (dbMessage.Contains("FOREIGN KEY constraint failed", StringComparison.OrdinalIgnoreCase) ||
                dbMessage.Contains("violates foreign key constraint", StringComparison.OrdinalIgnoreCase))
                return "Cannot delete this record as it is referenced by other records.";

            if (dbMessage.Contains("NOT NULL constraint failed", StringComparison.OrdinalIgnoreCase) ||
                dbMessage.Contains("not null", StringComparison.OrdinalIgnoreCase))
                return "A required field is missing.";

            return "Please check your input and try again.";
        }
    }
}
