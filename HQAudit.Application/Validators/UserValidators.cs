using FluentValidation;
using HQAudit.Application.DTOs.Users;

namespace HQAudit.Application.Validators;

/// <summary>
/// Validator for create user requests
/// </summary>
public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email must be a valid email address")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100).WithMessage("First name must not exceed 100 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100).WithMessage("Last name must not exceed 100 characters");

        RuleFor(x => x.TemporaryPassword)
            .NotEmpty().WithMessage("Temporary password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character");

        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("Role is required")
            .Must(r => new[] { "Admin", "Inspector", "Manager" }.Contains(r))
            .WithMessage("Role must be Admin, Inspector, or Manager");

        RuleFor(x => x.EstablishmentId)
            .Null().When(x => x.Role == "Admin")
            .WithMessage("Admin users cannot be assigned to an establishment")
            .NotNull().When(x => x.Role != "Admin")
            .WithMessage("Non-admin users must be assigned to an establishment");
    }
}

/// <summary>
/// Validator for update user requests
/// </summary>
public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100).WithMessage("First name must not exceed 100 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100).WithMessage("Last name must not exceed 100 characters");

        RuleFor(x => x.Role)
            .Must(r => new[] { "Admin", "Inspector", "Manager" }.Contains(r))
            .WithMessage("Role must be Admin, Inspector, or Manager");

        RuleFor(x => x.EstablishmentId)
            .Null().When(x => x.Role == "Admin")
            .WithMessage("Admin users cannot be assigned to an establishment")
            .NotNull().When(x => x.Role != "Admin")
            .WithMessage("Non-admin users must be assigned to an establishment");
    }
}

/// <summary>
/// Validator for activate user requests
/// </summary>
public class ActivateUserRequestValidator : AbstractValidator<ActivateUserRequest>
{
    public ActivateUserRequestValidator()
    {
        RuleFor(x => x.IsActive)
            .NotNull().WithMessage("IsActive status is required");
    }
}
