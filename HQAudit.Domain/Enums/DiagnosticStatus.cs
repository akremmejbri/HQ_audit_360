namespace HQAudit.Domain.Enums;

/// <summary>
/// Diagnostic status
/// </summary>
public enum DiagnosticStatus
{
    /// <summary>
    /// Diagnostic in draft state
    /// </summary>
    Draft,

    /// <summary>
    /// Diagnostic currently in progress
    /// </summary>
    InProgress,

    /// <summary>
    /// Diagnostic has been completed
    /// </summary>
    Completed,

    /// <summary>
    /// Diagnostic has been submitted
    /// </summary>
    Submitted
}
