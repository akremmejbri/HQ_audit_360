using HQAudit.Domain.Common;
using HQAudit.Domain.Enums;

namespace HQAudit.Domain.Entities;

/// <summary>
/// Alert entity for non-conformances and issues found during diagnostic
/// </summary>
public class Alert : BaseEntity
{
    /// <summary>
    /// Associated diagnostic ID
    /// </summary>
    public Guid DiagnosticId { get; set; }

    /// <summary>
    /// Associated criterion ID
    /// </summary>
    public Guid CriterionId { get; set; }

    /// <summary>
    /// Alert severity level
    /// </summary>
    public AlertSeverity Severity { get; set; }

    /// <summary>
    /// Alert message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Whether the alert has been resolved
    /// </summary>
    public bool IsResolved { get; set; } = false;

    /// <summary>
    /// Timestamp when the alert was resolved
    /// </summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>
    /// User ID who resolved the alert
    /// </summary>
    public Guid? ResolvedBy { get; set; }

    /// <summary>
    /// Notes about the resolution
    /// </summary>
    public string? ResolutionNotes { get; set; }

    /// <summary>
    /// Reference to the diagnostic
    /// </summary>
    public virtual Diagnostic? Diagnostic { get; set; }

    /// <summary>
    /// Reference to the criterion
    /// </summary>
    public virtual Criterion? Criterion { get; set; }

    /// <summary>
    /// Reference to the user who resolved the alert
    /// </summary>
    public virtual ApplicationUser? ResolvedByUser { get; set; }
}
