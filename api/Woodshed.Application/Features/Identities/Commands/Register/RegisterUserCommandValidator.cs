using FluentValidation;
using Woodshed.Application.Validation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Identities.Commands.Register;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Account.Email)
            .NotEmpty()
            .MaximumLength(256)
            .EmailAddress(FluentValidation.Validators.EmailValidationMode.AspNetCoreCompatible)
            .WithMessage("{PropertyName} must be a valid email.");

        RuleFor(x => x.Account.Password)
            .NotEmpty()
            .Length(6, 512)
            .Matches("[0-9]")
            .WithMessage("Password must contain at least one digit")
            .Matches("[a-z]")
            .WithMessage("Password must contain at least one lowercase letter")
            .Matches("[A-Z]")
            .WithMessage("Password must contain at least one uppercase letter")
            .Matches("[^a-zA-Z0-9]")
            .WithMessage("Password must contain at least one symbol");

        RuleFor(x => x.Account.NickName).NickName();

        RuleFor(x => x.Account.Name).MaximumLength(UserConstraints.NameMaxLength);

        RuleFor(x => x.Account.LastName).MaximumLength(UserConstraints.LastNameMaxLength);

        RuleFor(x => x.Account.Biography).MaximumLength(UserConstraints.BiographyMaxLength);
    }
}
