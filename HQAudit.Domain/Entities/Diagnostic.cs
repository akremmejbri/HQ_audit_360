using HQAudit.Domain.Common;
using HQAudit.Domain.Enums;
using HQAudit.Domain.ValueObjects;

namespace HQAudit.Domain.Entities;

/// <summary>
/// Diagnostic entity for food service audits
/// </summary>
public class Diagnostic : BaseEntity
{
    /// <summary>
    /// Associated establishment ID
    /// </summary>
    public Guid EstablishmentId { get; set; }

    /// <summary>
    /// Inspector who created this diagnostic
    /// </summary>
    public Guid InspectorId { get; set; }

    /// <summary>
    /// Diagnostic date
    /// </summary>
    public DateTime DiagnosticDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Final score (calculated from items)
    /// </summary>
    public decimal? FinalScore { get; set; }

    /// <summary>
    /// Current status of the diagnostic
    /// </summary>
    public DiagnosticStatus Status { get; set; } = DiagnosticStatus.Draft;

    /// <summary>
    /// Notes about the diagnostic
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Photos taken during diagnostic (stored as JSON)
    /// </summary>
    public string? PhotosJson { get; set; }

    /// <summary>
    /// Next scheduled audit date
    /// </summary>
    public DateTime? NextAuditDate { get; set; }

    /// <summary>
    /// Reference to the establishment
    /// </summary>
    public virtual Establishment? Establishment { get; set; }

    /// <summary>
    /// Reference to the inspector
    /// </summary>
    public virtual ApplicationUser? Inspector { get; set; }

    /// <summary>
    /// Diagnostic items (checklist entries)
    /// </summary>
    public virtual ICollection<DiagnosticItem> Items { get; set; } = new List<DiagnosticItem>();

    /// <summary>
    /// Alerts related to this diagnostic
    /// </summary>
    public virtual ICollection<Alert> Alerts { get; set; } = new List<Alert>();

    /// <summary>
    /// Calculate final score based on items
    /// </summary>
    public void CalculateFinalScore()
    {
        if (!Items.Any())
        {
            FinalScore = null;
            return;
        }

        var categoriesByWeight = Items
            .GroupBy(i => i.Criterion?.Category?.Id)
            .ToList();

        decimal totalScore = 0;
        int totalWeight = 0;

        foreach (var categoryGroup in categoriesByWeight)
        {
            var category = categoryGroup.First().Criterion?.Category;
            if (category == null) continue;

            var categoryScore = (decimal)categoryGroup.Average(i => i.Score);
            totalScore += (categoryScore / 10) * category.Weight;
            totalWeight += category.Weight;
        }

        FinalScore = totalWeight > 0 ? (totalScore / totalWeight) * 100 : null;
    }
}

/// <summary>
/// Individual audit item within a diagnostic
/// </summary>
public class DiagnosticItem : BaseEntity
{
    /// <summary>
    /// Diagnostic ID (FK)
    /// </summary>
    public Guid DiagnosticId { get; set; }

    /// <summary>
    /// Criterion ID (FK)
    /// </summary>
    public Guid CriterionId { get; set; }

    /// <summary>
    /// Score given to this item
    /// </summary>
    public int Score { get; set; }

    /// <summary>
    /// Evaluator's comment
    /// </summary>
    public string? Comment { get; set; }
    /// <summary>
    /// Photos for this item (stored as JSON)
    /// </summary>
    public string? PhotosJson { get; set; }

    /// <summary>
    /// Computed property: is this item compliant
    /// </summary>
    public bool IsCompliant => Score >= (Criterion?.MaxScore ?? 0) * 0.8m;

    /// <summary>
    /// Reference to the diagnostic
    /// </summary>
    public virtual Diagnostic? Diagnostic { get; set; }

    /// <summary>
    /// Reference to the criterion
    /// </summary>
    public virtual Criterion? Criterion { get; set; }
}
