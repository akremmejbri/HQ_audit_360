# Global Exception Handling & Structured Logging

## Overview

The HQ-Audit API now includes enterprise-grade exception handling and structured logging using Serilog, providing:

- ✅ **Global Exception Handling** - All unhandled exceptions caught and converted to standardized API responses
- ✅ **Structured Logging** - JSON logs with correlation IDs, request/response tracking, and performance metrics
- ✅ **Correlation IDs** - Unique trace IDs for distributed request tracking across services
- ✅ **Request/Response Logging** - Comprehensive HTTP request and response logging
- ✅ **Environment-aware Configuration** - Different log levels for development vs. production
- ✅ **Rolling File Logs** - Automatic log rotation with retention policies

## Architecture

### Components

```
GlobalExceptionMiddleware
├─ Catches all unhandled exceptions
├─ Maps to appropriate HTTP status codes
├─ Returns standardized error responses
└─ Logs errors with correlation IDs

CorrelationIdMiddleware
├─ Generates or reads correlation ID from header
├─ Adds to response headers for client tracking
└─ Pushes to Serilog LogContext for enrichment

RequestResponseLoggingMiddleware
├─ Logs HTTP request details (method, path, headers, body)
├─ Measures response duration
├─ Logs HTTP response details (status, headers, body)
└─ Performance metrics (elapsed milliseconds)

LoggingConfiguration
├─ Configures Serilog with multiple sinks
├─ Environment-specific log levels
├─ Console and file outputs
└─ Structured JSON formatting
```

## Exception Handling

### Supported Exception Types

| Exception | HTTP Status | Message | Use Case |
|-----------|------------|---------|----------|
| `ValidationException` | 400 | Validation failed | FluentValidation errors |
| `DbUpdateConcurrencyException` | 409 | Resource modified by another user | Optimistic concurrency failures |
| `DbUpdateException` | 400 | Database operation failed | Constraint violations, FK failures |
| `KeyNotFoundException` | 404 | Resource not found | Entity lookup failures |
| `ArgumentException` | 400 | Custom message | Invalid argument values |
| `UnauthorizedAccessException` | 401 | Not authorized | Access control violations |
| `InvalidOperationException` | 400 | Custom message | General invalid operations |
| All others | 500 | Unexpected error | Unhandled exceptions |

### Response Format

All error responses follow the standardized format:

```json
{
  "success": false,
  "message": "Human-friendly error description",
  "data": null,
  "errors": {
    "fieldName": ["Error message 1", "Error message 2"]
  },
  "correlationId": "550e8400-e29b-41d4-a716-446655440000"
}
```

### Validation Error Example

```json
{
  "success": false,
  "message": "Validation failed",
  "data": null,
  "errors": {
    "email": ["Email must be a valid email address", "Email is required"],
    "password": ["Password must be at least 8 characters"]
  },
  "correlationId": "550e8400-e29b-41d4-a716-446655440000"
}
```

### Database Error Handling

The middleware provides user-friendly messages for common database errors:

- **Unique Constraint Violations**: "This value already exists. Please use a unique value."
- **Foreign Key Violations**: "Cannot delete this record as it is referenced by other records."
- **NOT NULL Violations**: "A required field is missing."

## Structured Logging

### Log Levels

| Level | Development | Production | Use |
|-------|-------------|-----------|-----|
| Information | ✅ | ❌ | Normal application flow |
| Warning | ✅ | ✅ | Potentially harmful situations |
| Error | ✅ | ✅ | Error events |
| Fatal | ✅ | ✅ | Very severe errors |

### Log Enrichment

Every log entry is enriched with:

```json
{
  "Timestamp": "2026-02-08T12:34:56.789Z",
  "Level": "Information",
  "MessageTemplate": "User {UserId} logged in successfully",
  "UserId": "550e8400-e29b-41d4-a716-446655440000",
  "CorrelationId": "550e8400-e29b-41d4-a716-446655440000",
  "Application": "HQAudit.API",
  "Environment": "Development",
  "ThreadId": 5,
  "MachineName": "DESKTOP-ABC123"
}
```

### Log Locations

| Log File | Content | Rotation |
|----------|---------|----------|
| `Logs/application-*.log` | All application logs | Daily |
| `Logs/errors-*.log` | Error and Fatal logs only | Daily |
| Console output | All logs (development) | N/A |

Logs are stored in JSON Compact format for easy parsing and analysis.

## Correlation IDs

### Purpose

Correlation IDs enable distributed request tracing across multiple services and components:

```
Client Request
    ↓ (includes X-Correlation-ID header)
API Server
    ↓ (logs with correlation ID)
Database
Database Logs
    ↑ (same correlation ID)
Response to Client
    ↑ (returns X-Correlation-ID header)
```

### Usage

**Providing a Correlation ID:**

```http
GET /api/establishments
X-Correlation-ID: 550e8400-e29b-41d4-a716-446655440000
```

**Auto-generated if not provided:**

If the client doesn't supply a correlation ID, the API automatically generates one using `Guid.NewGuid()`.

**Response includes Correlation ID:**

```http
HTTP/1.1 200 OK
X-Correlation-ID: 550e8400-e29b-41d4-a716-446655440000

{
  "success": true,
  "correlationId": "550e8400-e29b-41d4-a716-446655440000"
}
```

## Request/Response Logging

### What Gets Logged

**Request Logging:**
- HTTP method (GET, POST, PUT, DELETE, etc.)
- Request path and query parameters
- Content-Type header
- Content-Length
- Request body (for POST/PUT/PATCH with JSON)
- Timestamp

**Response Logging:**
- HTTP status code
- Content-Type header
- Response body (if JSON)
- Duration in milliseconds
- Timestamp

### Example Request Log

```json
{
  "@t": "2026-02-08T12:34:56.789Z",
  "@mt": "HTTP Request:\n  Method: POST\n  Path: /api/auth/login\n  Content-Type: application/json\n  Content-Length: 45",
  "Method": "POST",
  "Path": "/api/auth/login",
  "CorrelationId": "550e8400-e29b-41d4-a716-446655440000"
}
```

### Example Response Log

```json
{
  "@t": "2026-02-08T12:34:56.850Z",
  "@mt": "HTTP Response:\n  Status Code: 200\n  Content-Type: application/json\n  Duration: 61ms",
  "StatusCode": 200,
  "Duration": 61,
  "CorrelationId": "550e8400-e29b-41d4-a716-446655440000"
}
```

## Configuration

### Development Environment

Default configuration in `appsettings.Development.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

- Console output enabled
- All Information+ level logs written to files
- Verbose request/response logging
- Database query logging enabled

### Production Environment

Configure in `appsettings.Production.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning",
      "HQAudit": "Information"
    }
  }
}
```

- Warning level minimum
- Only errors and fatal logs to console
- Application-specific logs at Information level
- Database query logging disabled (performance)

## Usage Examples

### Logging Information

```csharp
using Serilog;

// Log a message
Log.Information("User {UserId} logged in", userId);

// Log with structured properties
Log.Information("Order {OrderId} created by {UserId} with total {Total:C}", 
    orderId, userId, totalAmount);

// With exception context
try
{
    // some operation
}
catch (Exception ex)
{
    Log.Error(ex, "Failed to process order {OrderId}", orderId);
}
```

### Using Correlation IDs in Services

```csharp
using Serilog.Context;

public async Task<Result> ProcessAsync(string correlationId)
{
    using (LogContext.PushProperty("CorrelationId", correlationId))
    {
        Log.Information("Processing started");
        // Your service code here
        Log.Information("Processing completed");
    }
}
```

### Handling Exceptions in Controllers

```csharp
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        // FluentValidation automatically throws ValidationException
        // GlobalExceptionMiddleware catches it and returns 400 with validation errors
        
        try
        {
            var user = await _userService.CreateAsync(request);
            return Ok(ApiResponse<UserDto>.SuccessResponse(user, "User created successfully"));
        }
        catch (InvalidOperationException ex)
        {
            // Converted to 400 by GlobalExceptionMiddleware
            throw;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Unexpected error creating user");
            // Converted to 500 by GlobalExceptionMiddleware
            throw;
        }
    }
}
```

## Log Analysis

### Finding Errors by Correlation ID

```powershell
# PowerShell example to search logs for a specific correlation ID
$correlationId = "550e8400-e29b-41d4-a716-446655440000"
Select-String -Pattern $correlationId -Path "Logs/errors-*.log"
```

### JSON Log Querying

Since logs are in compact JSON format, you can parse and query them:

```powershell
# Parse and filter logs
$logs = Get-Content "Logs/application-*.log" | 
    ForEach-Object { $_ | ConvertFrom-Json } |
    Where-Object { $_."@t" -gt "2026-02-08T00:00:00Z" -and $_.Level -eq "Error" }

$logs | Select-Object "@t", "@mt" | Format-Table
```

## Monitoring & Alerts

### Recommended Monitoring Points

1. **Error Rate**: Track errors per minute
2. **Slow Requests**: Alert on requests > 1000ms
3. **Database Errors**: Monitor DbUpdateException frequency
4. **Authentication Failures**: Track failed login attempts
5. **Resource Exhaustion**: Monitor memory and disk usage (log files)

### Log Rotation & Retention

- **Daily Rotation**: New log file created at midnight (00:00 UTC)
- **Retention Policy**: 
  - Application logs: 30 days
  - Error logs: 30 days
  - Old files automatically deleted

Example log file names:
```
application-20260208.log
application-20260207.log
errors-20260208.log
errors-20260207.log
```

## Best Practices

1. **Use Correlation IDs**: Always pass correlation ID in inter-service calls
2. **Structured Logging**: Use named properties instead of string concatenation
3. **Avoid Logging Secrets**: Never log passwords, tokens, or sensitive data
4. **Log Performance Metrics**: Include duration for database and external API calls
5. **Meaningful Messages**: Use descriptive messages with context
6. **Log Levels**: Use appropriate levels (Info for normal flow, Warning for potential issues, Error for failures)

## Troubleshooting

### Logs Not Appearing

**Issue**: Logs directory doesn't exist or is read-only

**Solution**:
```powershell
# Ensure Logs directory exists and is writable
$logsPath = "C:\Users\akrem\HQ_audit\HQAudit.API\Logs"
If (!(Test-Path $logsPath)) { New-Item -ItemType Directory -Path $logsPath }
```

### Log Files Growing Too Large

**Issue**: Disk space consumed by old logs

**Solution**:
- Default retention is 30 days
- Logs are rotated daily
- Manually delete old logs:
```powershell
Remove-Item "Logs/*" -Include "*.log" -DaysOlderThan 30
```

### Not Seeing Request/Response Logs

**Issue**: RequestResponseLoggingMiddleware configured but logs missing

**Solution**:
- Verify middleware is registered in Program.cs before routing
- Check log level isn't set too high (should be Information+)
- Ensure logger is configured in LoggingConfiguration

## Files Reference

- **Middleware**: `HQAudit.API/Middleware/GlobalExceptionMiddleware.cs`, `CorrelationIdMiddleware.cs`, `RequestResponseLoggingMiddleware.cs`
- **Configuration**: `HQAudit.API/Logging/LoggingConfiguration.cs`
- **Program Setup**: `HQAudit.API/Program.cs` (Serilog integration)
- **Settings**: `HQAudit.API/appsettings.json` (log levels)

---

**Global exception handling and structured logging implementation complete! 🎯**
