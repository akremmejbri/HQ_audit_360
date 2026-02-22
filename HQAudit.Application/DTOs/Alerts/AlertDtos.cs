using HQAudit.Domain.Enums;

namespace HQAudit.Application.DTOs.Alerts;

/// <summary>
/// Alert response DTO
/// </summary>
public class AlertResponse
{
    /// <summary>
    /// Alert ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public Guid DiagnosticId { get; set; }

    /// <summary>
    /// Alert severity
    /// </summary>
    public AlertSeverity Severity { get; set; }

    /// <summary>
    /// Alert message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Is the alert resolved
    /// </summary>
    public bool IsResolved { get; set; }

    /// <summary>
    /// Resolution notes
    /// </summary>
    public string? ResolutionNotes { get; set; }

    /// <summary>
    /// User who resolved the alert
    /// </summary>
    public Guid? ResolvedBy { get; set; }

    /// <summary>
    /// Resolution date
    /// </summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>
    /// Creation date
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Modification date
    /// </summary>
    public DateTime? ModifiedAt { get; set; }
}
