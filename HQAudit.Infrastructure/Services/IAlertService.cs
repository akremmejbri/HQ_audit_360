using HQAudit.Shared.Common;

namespace HQAudit.Infrastructure.Services;

/// <summary>
/// Interface for alert management services
/// </summary>
public interface IAlertService
{
    /// <summary>
    /// Get alert by ID
    /// </summary>
    Task<dynamic?> GetAlertByIdAsync(Guid alertId);

    /// <summary>
    /// List alerts with filtering and pagination
    /// </summary>
    Task<PaginatedResponse<dynamic>> ListAlertsAsync(
        Guid? establishmentId = null,
        string? severity = null,
        bool? isResolved = null,
        int pageNumber = 1,
        int pageSize = 10);

    /// <summary>
    /// List unresolved alerts for an establishment
    /// </summary>
    Task<List<dynamic>> GetUnresolvedAlertsAsync(Guid establishmentId);

    /// <summary>
    /// Resolve an alert
    /// </summary>
    Task<object> ResolveAlertAsync(Guid alertId, string resolutionNotes, Guid resolvedBy);

    /// <summary>
    /// Create alerts for low scores in a diagnostic
    /// </summary>
    Task CreateAlertsForDiagnosticAsync(Guid diagnosticId);

    /// <summary>
    /// Get alert statistics for an establishment
    /// </summary>
    Task<dynamic?> GetAlertStatsAsync(Guid establishmentId);

    /// <summary>
    /// Get critical alerts (high severity and unresolved)
    /// </summary>
    Task<List<dynamic>> GetCriticalAlertsAsync();
}
