using FluentValidation;

namespace Woodshed.Application.Features.Identities.Commands.Register;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Account.Email)
            .NotNull().NotEmpty()
            .MinimumLength(3)
            .WithMessage("Email is required and must have at least 3 characters")
            .MaximumLength(256)
            .WithMessage("Email must not exceed 256 characters")
            .EmailAddress(FluentValidation.Validators.EmailValidationMode.AspNetCoreCompatible)
            .WithMessage("Must be a valid email");

        RuleFor(x => x.Account.Password)
            .NotNull().NotEmpty()
            .MinimumLength(6)
            .WithMessage("Password is required and must have at least 6 characters")
            .MaximumLength(512)
            .WithMessage("Password must not exceed 512 characters")
            .Matches("[0-9]")
            .WithMessage("Password must contain at least one digit")
            .Matches("[a-z]")
            .WithMessage("Password must contain at least one lowercase letter")
            .Matches("[A-Z]")
            .WithMessage("Password must contain at least one uppercase letter")
            .Matches("[^a-zA-Z0-9]")
            .WithMessage("Password must contain at least one symbol");

        RuleFor(x => x.Account.NickName)
            .NotNull().NotEmpty()
            .MinimumLength(3)
            .WithMessage("NickName is required and must have at least 3 characters")
            .MaximumLength(64)
            .WithMessage("NickName must not exceed 64 characters")
            .Matches("^[a-zA-Z0-9_.]+$")
            .WithMessage("Nickname can only contain letters, numbers, dots, and underscores.");

        RuleFor(x => x.Account.Name)
            .MaximumLength(155)
            .WithMessage("Name must not exceed 155 characters");

        RuleFor(x => x.Account.LastName)
            .MaximumLength(155)
            .WithMessage("LastName must not exceed 155 characters");

        RuleFor(x => x.Account.Biography)
            .MaximumLength(1024)
            .WithMessage("Biography must not exceed 1024 characters");
    }
}
