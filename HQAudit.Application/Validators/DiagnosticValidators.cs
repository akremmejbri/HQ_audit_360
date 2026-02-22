using FluentValidation;
using HQAudit.Application.DTOs.Diagnostics;

namespace HQAudit.Application.Validators;

/// <summary>
/// Validator for create diagnostic requests
/// </summary>
public class CreateDiagnosticRequestValidator : AbstractValidator<CreateDiagnosticRequest>
{
    public CreateDiagnosticRequestValidator()
    {
        RuleFor(x => x.EstablishmentId)
            .NotEmpty().WithMessage("Establishment ID is required");

        RuleFor(x => x.DiagnosticDate)
            .NotEmpty().WithMessage("Diagnostic date is required")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Diagnostic date cannot be in the future");

        RuleFor(x => x.Notes)
            .MaximumLength(5000).WithMessage("Notes must not exceed 5000 characters")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}

/// <summary>
/// Validator for add diagnostic item requests
/// </summary>
public class AddDiagnosticItemRequestValidator : AbstractValidator<AddDiagnosticItemRequest>
{
    public AddDiagnosticItemRequestValidator()
    {
        RuleFor(x => x.CriterionId)
            .NotEmpty().WithMessage("Criterion ID is required");

        RuleFor(x => x.Score)
            .NotNull().WithMessage("Score is required")
            .GreaterThanOrEqualTo(0).WithMessage("Score cannot be negative")
            .LessThanOrEqualTo(10).WithMessage("Score cannot exceed 10");

        RuleFor(x => x.Comment)
            .MaximumLength(1000).WithMessage("Comment must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Comment));
    }
}

/// <summary>
/// Validator for update diagnostic item requests
/// </summary>
public class UpdateDiagnosticItemRequestValidator : AbstractValidator<UpdateDiagnosticItemRequest>
{
    public UpdateDiagnosticItemRequestValidator()
    {
        RuleFor(x => x.Score)
            .NotNull().WithMessage("Score is required")
            .GreaterThanOrEqualTo(0).WithMessage("Score cannot be negative")
            .LessThanOrEqualTo(10).WithMessage("Score cannot exceed 10");

        RuleFor(x => x.Comment)
            .MaximumLength(1000).WithMessage("Comment must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Comment));
    }
}

/// <summary>
/// Validator for submit diagnostic requests
/// </summary>
public class SubmitDiagnosticRequestValidator : AbstractValidator<SubmitDiagnosticRequest>
{
    public SubmitDiagnosticRequestValidator()
    {
        RuleFor(x => x.Notes)
            .MaximumLength(5000).WithMessage("Notes must not exceed 5000 characters")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
