using HQAudit.Domain.Enums;

namespace HQAudit.Application.DTOs.Diagnostics;

/// <summary>
/// Create diagnostic request
/// </summary>
public class CreateDiagnosticRequest
{
    /// <summary>
    /// Establishment ID
    /// </summary>
    public Guid EstablishmentId { get; set; }

    /// <summary>
    /// Diagnostic date
    /// </summary>
    public DateTime DiagnosticDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Notes about the diagnostic
    /// </summary>
    public string? Notes { get; set; }
}

/// <summary>
/// Add diagnostic item request
/// </summary>
public class AddDiagnosticItemRequest
{
    /// <summary>
    /// Criterion ID
    /// </summary>
    public Guid CriterionId { get; set; }

    /// <summary>
    /// Score given
    /// </summary>
    public int Score { get; set; }

    /// <summary>
    /// Evaluator comment
    /// </summary>
    public string? Comment { get; set; }
}

/// <summary>
/// Update diagnostic item request
/// </summary>
public class UpdateDiagnosticItemRequest
{
    /// <summary>
    /// Score given
    /// </summary>
    public int? Score { get; set; }

    /// <summary>
    /// Evaluator comment
    /// </summary>
    public string? Comment { get; set; }
}

/// <summary>
/// Submit diagnostic request
/// </summary>
public class SubmitDiagnosticRequest
{
    /// <summary>
    /// Next audit scheduled date
    /// </summary>
    public DateTime? NextAuditDate { get; set; }

    /// <summary>
    /// Final notes
    /// </summary>
    public string? Notes { get; set; }
}

/// <summary>
/// Diagnostic item response
/// </summary>
public class DiagnosticItemResponse
{
    /// <summary>
    /// Item ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Criterion ID
    /// </summary>
    public Guid CriterionId { get; set; }

    /// <summary>
    /// Criterion code
    /// </summary>
    public string? CriterionCode { get; set; }

    /// <summary>
    /// Criterion description
    /// </summary>
    public string? CriterionDescription { get; set; }

    /// <summary>
    /// Maximum score for this criterion
    /// </summary>
    public int MaxScore { get; set; }

    /// <summary>
    /// Score given
    /// </summary>
    public int Score { get; set; }

    /// <summary>
    /// Comment
    /// </summary>
    public string? Comment { get; set; }

    /// <summary>
    /// Is compliant
    /// </summary>
    public bool IsCompliant { get; set; }
}

/// <summary>
/// Diagnostic response
/// </summary>
public class DiagnosticResponse
{
    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Establishment ID
    /// </summary>
    public Guid EstablishmentId { get; set; }

    /// <summary>
    /// Establishment name
    /// </summary>
    public string? EstablishmentName { get; set; }

    /// <summary>
    /// Inspector ID
    /// </summary>
    public Guid InspectorId { get; set; }

    /// <summary>
    /// Inspector name
    /// </summary>
    public string? InspectorName { get; set; }

    /// <summary>
    /// Diagnostic date
    /// </summary>
    public DateTime DiagnosticDate { get; set; }

    /// <summary>
    /// Final score
    /// </summary>
    public decimal? FinalScore { get; set; }

    /// <summary>
    /// Current status
    /// </summary>
    public DiagnosticStatus Status { get; set; }

    /// <summary>
    /// Notes
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Next audit date
    /// </summary>
    public DateTime? NextAuditDate { get; set; }

    /// <summary>
    /// Diagnostic items
    /// </summary>
    public List<DiagnosticItemResponse> Items { get; set; } = new();

    /// <summary>
    /// Creation date
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Modification date
    /// </summary>
    public DateTime? ModifiedAt { get; set; }
}
