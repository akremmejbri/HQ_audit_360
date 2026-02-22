using Serilog;
using System.Diagnostics;
using System.Text;

namespace HQAudit.API.Middleware
{
    /// <summary>
    /// Middleware for logging HTTP requests and responses with performance metrics
    /// </summary>
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Log request details
            await LogRequestAsync(context);

            // Measure response time
            var stopwatch = Stopwatch.StartNew();

            // Store original response body stream
            var originalBodyStream = context.Response.Body;
            using (var responseBody = new MemoryStream())
            {
                context.Response.Body = responseBody;

                try
                {
                    await _next(context);
                    stopwatch.Stop();

                    // Log response details
                    await LogResponseAsync(context, stopwatch.ElapsedMilliseconds);
                }
                finally
                {
                    // Copy response body back to original stream
                    await responseBody.CopyToAsync(originalBodyStream);
                }
            }
        }

        private static async Task LogRequestAsync(HttpContext context)
        {
            context.Request.EnableBuffering();

            var request = context.Request;
            var requestBody = string.Empty;

            // Only log body for POST/PUT/PATCH requests
            if (request.ContentLength > 0 && IsContentTypeJson(request.ContentType))
            {
                using (var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true))
                {
                    requestBody = await reader.ReadToEndAsync();
                    request.Body.Position = 0; // Reset stream position
                }
            }

            var logMessage = new StringBuilder();
            logMessage.AppendLine($"HTTP Request:");
            logMessage.AppendLine($"  Method: {request.Method}");
            logMessage.AppendLine($"  Path: {request.Path}{request.QueryString}");
            logMessage.AppendLine($"  Content-Type: {request.ContentType}");
            logMessage.AppendLine($"  Content-Length: {request.ContentLength}");

            if (!string.IsNullOrEmpty(requestBody))
            {
                logMessage.AppendLine($"  Body: {TruncateString(requestBody, 500)}");
            }

            Log.Information(logMessage.ToString().TrimEnd());
        }

        private Task LogResponseAsync(HttpContext context, long elapsedMilliseconds)
        {
            var response = context.Response;
            var responseBody = string.Empty;

            if (response.Body.CanSeek)
            {
                response.Body.Seek(0, SeekOrigin.Begin);
                using (var reader = new StreamReader(response.Body, Encoding.UTF8, leaveOpen: true))
                {
                    responseBody = reader.ReadToEnd();
                    response.Body.Seek(0, SeekOrigin.Begin);
                }
            }

            var logMessage = new StringBuilder();
            logMessage.AppendLine($"HTTP Response:");
            logMessage.AppendLine($"  Status Code: {response.StatusCode}");
            logMessage.AppendLine($"  Content-Type: {response.ContentType}");
            logMessage.AppendLine($"  Duration: {elapsedMilliseconds}ms");

            if (!string.IsNullOrEmpty(responseBody) && IsContentTypeJson(response.ContentType))
            {
                logMessage.AppendLine($"  Body: {TruncateString(responseBody, 500)}");
            }

            _logger.LogInformation(logMessage.ToString().TrimEnd());
            return Task.CompletedTask;
        }

        private static bool IsContentTypeJson(string? contentType)
        {
            return !string.IsNullOrEmpty(contentType) && 
                   (contentType.Contains("application/json", StringComparison.OrdinalIgnoreCase) ||
                    contentType.Contains("application/json-patch", StringComparison.OrdinalIgnoreCase));
        }

        private static string TruncateString(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
                return value;

            return value.Substring(0, maxLength) + "...";
        }
    }
}
