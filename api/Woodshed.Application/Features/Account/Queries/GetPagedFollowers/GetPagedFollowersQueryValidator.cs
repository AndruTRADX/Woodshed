using FluentValidation;
using Woodshed.Domain.Constraints;
using Woodshed.Application.Specifications;

namespace Woodshed.Application.Features.Account.Queries.GetPagedFollowers;

public class GetPagedFollowersQueryValidator : SpecificationParamsValidator<GetPagedFollowersQuery>
{
    public GetPagedFollowersQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotNull()
            .NotEmpty()
            .WithMessage("UserId is Required.")
            .Length(EntityConstraints.IdLength)
            .WithMessage($"UserId must be {EntityConstraints.IdLength} characters");
    }
}
