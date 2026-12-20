using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Account.Actions.FollowAccount;

public class FollowAccountActionValidator : AbstractValidator<FollowAccountAction>
{
    public FollowAccountActionValidator()
    {
        RuleFor(x => x.TargetUserId)
            .NotNull()
            .NotEmpty()
            .WithMessage("TargetUserId is Required.")
            .Length(EntityConstraints.IdLength)
            .WithMessage($"TargetUserId must be {EntityConstraints.IdLength} characters");
    }
}
