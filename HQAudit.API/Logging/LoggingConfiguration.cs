using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting.Compact;

namespace HQAudit.API.Logging
{
    /// <summary>
    /// Configures Serilog for structured logging with correlation IDs and request tracing
    /// </summary>
    public static class LoggingConfiguration
    {
        /// <summary>
        /// Configures the logger with file and console outputs, correlation IDs, and environment-specific settings
        /// </summary>
        public static Logger ConfigureLogger(IConfiguration configuration, IHostEnvironment environment)
        {
            var logPath = Path.Combine(AppContext.BaseDirectory, "Logs");
            
            // Create Logs directory if it doesn't exist
            Directory.CreateDirectory(logPath);

            var logger = new LoggerConfiguration()
                // Minimum log level based on environment
                .MinimumLevel.Is(environment.IsProduction() ? LogEventLevel.Warning : LogEventLevel.Information)
                
                // Override specific namespaces
                .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Information)
                .MinimumLevel.Override("HQAudit", LogEventLevel.Information)

                // Enrich logs with additional context
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Application", "HQAudit.API")
                .Enrich.WithProperty("Environment", environment.EnvironmentName)
                .Enrich.WithEnvironmentName()
                .Enrich.WithThreadId()

                // Console output (always enabled for development and errors)
                .WriteTo.Console(outputTemplate: 
                    "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz}] [{Level:u3}] {Message:lj}{NewLine}{Exception}")

                // File output with rolling policy
                .WriteTo.File(
                    path: Path.Combine(logPath, "application-.log"),
                    rollingInterval: Serilog.RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    formatter: new CompactJsonFormatter())

                // Separate error log file
                .WriteTo.File(
                    path: Path.Combine(logPath, "errors-.log"),
                    restrictedToMinimumLevel: LogEventLevel.Error,
                    rollingInterval: Serilog.RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    formatter: new CompactJsonFormatter())
                
                .CreateLogger();

            return logger;
        }
    }
}
