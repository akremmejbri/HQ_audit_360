using Serilog.Context;

namespace HQAudit.API.Middleware
{
    /// <summary>
    /// Middleware for adding correlation IDs to all requests for distributed tracing
    /// </summary>
    public class CorrelationIdMiddleware
    {
        private readonly RequestDelegate _next;
        private const string CorrelationIdHeaderName = "X-Correlation-ID";

        public CorrelationIdMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task InvokeAsync(HttpContext context)
        {
            // Get existing correlation ID from request header or generate new one
            var correlationId = context.Request.Headers.TryGetValue(CorrelationIdHeaderName, out var correlationIdValue)
                ? correlationIdValue.ToString()
                : Guid.NewGuid().ToString();

            // Add to response headers
            context.Response.Headers.Append(CorrelationIdHeaderName, correlationId);

            // Push to Serilog LogContext for enrichment
            using (LogContext.PushProperty("CorrelationId", correlationId))
            {
                return _next(context);
            }
        }
    }
}
