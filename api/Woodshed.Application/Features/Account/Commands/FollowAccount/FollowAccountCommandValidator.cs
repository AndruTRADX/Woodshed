using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.Account.Commands.FollowAccount;

public class FollowAccountCommandValidator : AbstractValidator<FollowAccountCommand>
{
    public FollowAccountCommandValidator()
    {
        RuleFor(x => x.TargetUserId).EntityId();
    }
}
