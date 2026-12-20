using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.Account.Commands.Unfollow;

public class UnfollowAccountCommandValidator : AbstractValidator<UnfollowAccountCommand>
{
    public UnfollowAccountCommandValidator()
    {
        RuleFor(x => x.TargetUserId).EntityId();
    }
}
