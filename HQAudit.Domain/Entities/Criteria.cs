using HQAudit.Domain.Common;

namespace HQAudit.Domain.Entities;

/// <summary>
/// Criterion category for organizing audit criteria
/// </summary>
public class CriterionCategory : BaseEntity
{
    /// <summary>
    /// Category name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Category description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Weight percentage for scoring
    /// </summary>
    public int Weight { get; set; }

    /// <summary>
    /// Display order
    /// </summary>
    public int Order { get; set; }

    /// <summary>
    /// Criteria in this category
    /// </summary>
    public virtual ICollection<Criterion> Criteria { get; set; } = new List<Criterion>();
}

/// <summary>
/// Criterion entity for audit checklist items
/// </summary>
public class Criterion : BaseEntity
{
    /// <summary>
    /// Category ID (FK)
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Unique criterion code
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Criterion description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Whether this is a critical criterion
    /// </summary>
    public bool IsCritical { get; set; } = false;

    /// <summary>
    /// Maximum score for this criterion (1-10)
    /// </summary>
    public int MaxScore { get; set; } = 10;

    /// <summary>
    /// Guidance text for evaluators
    /// </summary>
    public string? Guidance { get; set; }

    /// <summary>
    /// Display order
    /// </summary>
    public int Order { get; set; }

    /// <summary>
    /// Reference to the category
    /// </summary>
    public virtual CriterionCategory? Category { get; set; }

    /// <summary>
    /// Diagnostic items using this criterion
    /// </summary>
    public virtual ICollection<DiagnosticItem> DiagnosticItems { get; set; } = new List<DiagnosticItem>();
}
