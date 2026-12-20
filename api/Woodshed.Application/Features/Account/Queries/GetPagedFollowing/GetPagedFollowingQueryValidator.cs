using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.Account.Queries.GetPagedFollowing;

public class GetPagedFollowingQueryValidator : SpecificationParamsValidator<GetPagedFollowingQuery>
{
    public GetPagedFollowingQueryValidator()
    {
        RuleFor(x => x.UserId).EntityId();
    }
}
