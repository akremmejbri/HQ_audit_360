namespace HQAudit.Application.DTOs.Criteria;

/// <summary>
/// Criterion category response
/// </summary>
public class CriterionCategoryResponse
{
    /// <summary>
    /// Category ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Category name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Weight percentage
    /// </summary>
    public int Weight { get; set; }

    /// <summary>
    /// Display order
    /// </summary>
    public int Order { get; set; }
}

/// <summary>
/// Criterion response
/// </summary>
public class CriterionResponse
{
    /// <summary>
    /// Criterion ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Category ID
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Category name
    /// </summary>
    public string? CategoryName { get; set; }

    /// <summary>
    /// Criterion code
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Is critical criterion
    /// </summary>
    public bool IsCritical { get; set; }

    /// <summary>
    /// Maximum score
    /// </summary>
    public int MaxScore { get; set; }

    /// <summary>
    /// Guidance text
    /// </summary>
    public string? Guidance { get; set; }

    /// <summary>
    /// Display order
    /// </summary>
    public int Order { get; set; }
}

/// <summary>
/// Create criterion request
/// </summary>
public class CreateCriterionRequest
{
    /// <summary>
    /// Category ID
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Criterion code
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Is critical
    /// </summary>
    public bool IsCritical { get; set; }

    /// <summary>
    /// Maximum score
    /// </summary>
    public int MaxScore { get; set; } = 10;

    /// <summary>
    /// Guidance text
    /// </summary>
    public string? Guidance { get; set; }

    /// <summary>
    /// Order
    /// </summary>
    public int Order { get; set; }
}

/// <summary>
/// Update criterion request
/// </summary>
public class UpdateCriterionRequest
{
    /// <summary>
    /// Description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Is critical
    /// </summary>
    public bool? IsCritical { get; set; }

    /// <summary>
    /// Maximum score
    /// </summary>
    public int? MaxScore { get; set; }

    /// <summary>
    /// Guidance text
    /// </summary>
    public string? Guidance { get; set; }

    /// <summary>
    /// Order
    /// </summary>
    public int? Order { get; set; }
}
