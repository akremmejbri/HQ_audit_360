using FluentValidation;
using HQAudit.Application.DTOs.Criteria;

namespace HQAudit.Application.Validators;

/// <summary>
/// Validator for create criterion requests
/// </summary>
public class CreateCriterionRequestValidator : AbstractValidator<CreateCriterionRequest>
{
    public CreateCriterionRequestValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Category ID is required");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Criterion code is required")
            .MaximumLength(20).WithMessage("Code must not exceed 20 characters")
            .Matches(@"^[A-Z0-9\-]+$").WithMessage("Code must contain only uppercase letters, numbers, and hyphens");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters");

        RuleFor(x => x.MaxScore)
            .NotNull().WithMessage("Maximum score is required")
            .GreaterThanOrEqualTo(1).WithMessage("Maximum score must be at least 1")
            .LessThanOrEqualTo(10).WithMessage("Maximum score cannot exceed 10");

        RuleFor(x => x.Guidance)
            .MaximumLength(2000).WithMessage("Guidance must not exceed 2000 characters")
            .When(x => !string.IsNullOrEmpty(x.Guidance));

        RuleFor(x => x.Order)
            .NotNull().WithMessage("Display order is required")
            .GreaterThanOrEqualTo(0).WithMessage("Order cannot be negative");
    }
}

/// <summary>
/// Validator for update criterion requests
/// </summary>
public class UpdateCriterionRequestValidator : AbstractValidator<UpdateCriterionRequest>
{
    public UpdateCriterionRequestValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters");

        RuleFor(x => x.MaxScore)
            .NotNull().WithMessage("Maximum score is required")
            .GreaterThanOrEqualTo(1).WithMessage("Maximum score must be at least 1")
            .LessThanOrEqualTo(10).WithMessage("Maximum score cannot exceed 10");

        RuleFor(x => x.Guidance)
            .MaximumLength(2000).WithMessage("Guidance must not exceed 2000 characters")
            .When(x => !string.IsNullOrEmpty(x.Guidance));

        RuleFor(x => x.Order)
            .NotNull().WithMessage("Display order is required")
            .GreaterThanOrEqualTo(0).WithMessage("Order cannot be negative");
    }
}
