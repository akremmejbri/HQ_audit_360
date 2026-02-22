using FluentValidation;
using HQAudit.Application.DTOs.Establishments;

namespace HQAudit.Application.Validators;

/// <summary>
/// Validator for create establishment requests
/// </summary>
public class CreateEstablishmentRequestValidator : AbstractValidator<CreateEstablishmentRequest>
{
    public CreateEstablishmentRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Establishment name is required")
            .MaximumLength(100).WithMessage("Establishment name must not exceed 100 characters");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Establishment type is required")
            .IsInEnum().WithMessage("Invalid establishment type");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone number is required")
            .Matches(@"^[\d\s\-\+\(\)]+$").WithMessage("Phone number format is invalid");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email must be a valid email address");

        RuleFor(x => x.LicenseNumber)
            .NotEmpty().WithMessage("License number is required")
            .MaximumLength(50).WithMessage("License number must not exceed 50 characters");

        // Address validation
        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("Street address is required")
            .MaximumLength(200).WithMessage("Street address must not exceed 200 characters");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required")
            .MaximumLength(100).WithMessage("City must not exceed 100 characters");

        RuleFor(x => x.PostalCode)
            .NotEmpty().WithMessage("Postal code is required")
            .MaximumLength(20).WithMessage("Postal code must not exceed 20 characters");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country is required")
            .MaximumLength(100).WithMessage("Country must not exceed 100 characters");

        RuleFor(x => x.ManagerId)
            .NotNull().WithMessage("Manager assignment is required");
    }
}

/// <summary>
/// Validator for update establishment requests
/// </summary>
public class UpdateEstablishmentRequestValidator : AbstractValidator<UpdateEstablishmentRequest>
{
    public UpdateEstablishmentRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Establishment name is required")
            .MaximumLength(100).WithMessage("Establishment name must not exceed 100 characters");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Establishment type is required")
            .IsInEnum().WithMessage("Invalid establishment type");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone number is required")
            .Matches(@"^[\d\s\-\+\(\)]+$").WithMessage("Phone number format is invalid");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email must be a valid email address");

        RuleFor(x => x.LicenseNumber)
            .NotEmpty().WithMessage("License number is required")
            .MaximumLength(50).WithMessage("License number must not exceed 50 characters");

        // Address validation
        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("Street address is required")
            .MaximumLength(200).WithMessage("Street address must not exceed 200 characters");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required")
            .MaximumLength(100).WithMessage("City must not exceed 100 characters");

        RuleFor(x => x.PostalCode)
            .NotEmpty().WithMessage("Postal code is required")
            .MaximumLength(20).WithMessage("Postal code must not exceed 20 characters");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country is required")
            .MaximumLength(100).WithMessage("Country must not exceed 100 characters");
    }
}
