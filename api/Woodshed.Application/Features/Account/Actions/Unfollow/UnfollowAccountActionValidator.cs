using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Account.Actions.Unfollow;

public class UnfollowAccountActionValidator : AbstractValidator<UnfollowAccountAction>
{
    public UnfollowAccountActionValidator()
    {
        RuleFor(x => x.TargetUserId)
            .NotNull()
            .NotEmpty()
            .WithMessage("TargetUserId is Required.")
            .Length(EntityConstraints.IdLength)
            .WithMessage($"TargetUserId must be {EntityConstraints.IdLength} characters");
    }
}
