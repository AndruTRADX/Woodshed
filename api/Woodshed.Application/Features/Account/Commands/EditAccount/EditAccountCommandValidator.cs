using FluentValidation;
using Woodshed.Application.Validation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Account.Commands.EditAccount;

public class EditAccountCommandValidator : AbstractValidator<EditAccountCommand>
{
    public EditAccountCommandValidator()
    {
        RuleFor(x => x.Request.NickName).NickName();

        RuleFor(x => x.Request.Name).MaximumLength(UserConstraints.NameMaxLength);

        RuleFor(x => x.Request.LastName).MaximumLength(UserConstraints.LastNameMaxLength);

        RuleFor(x => x.Request.Biography).MaximumLength(UserConstraints.BiographyMaxLength);
    }
}