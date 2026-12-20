using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Account.Actions.EditAccount;

public class EditAccountActionValidator : AbstractValidator<EditAccountAction>
{
    public EditAccountActionValidator()
    {
        RuleFor(x => x.Request.NickName)
            .NotEmpty().WithMessage("Nickname is required.")
            .MinimumLength(UserConstraints.NickNameMinLength).WithMessage($"Nickname must be at least {UserConstraints.NickNameMinLength} characters long.")
            .MaximumLength(UserConstraints.NickNameMaxLength).WithMessage($"Nickname cannot exceed {UserConstraints.NickNameMaxLength} characters.")
            .Matches("^[a-zA-Z0-9_.]+$").WithMessage("Nickname can only contain letters, numbers, dots, and underscores.");

        RuleFor(x => x.Request.Name)
            .MaximumLength(UserConstraints.NameMaxLength).WithMessage($"Name cannot exceed {UserConstraints.NameMaxLength} characters.");

        RuleFor(x => x.Request.LastName)
            .MaximumLength(UserConstraints.LastNameMaxLength).WithMessage($"Last name cannot exceed {UserConstraints.LastNameMaxLength} characters.");

        RuleFor(x => x.Request.Biography)
            .MaximumLength(UserConstraints.BiographyMaxLength).WithMessage($"Biography cannot exceed {UserConstraints.BiographyMaxLength} characters.");
    }
}