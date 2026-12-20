using FluentValidation;
using Woodshed.Application.Validation;
using Woodshed.Application.Specifications;

namespace Woodshed.Application.Features.Account.Queries.GetPagedFollowing;

public class GetPagedFollowingQueryValidator : SpecificationParamsValidator<GetPagedFollowingQuery>
{
    public GetPagedFollowingQueryValidator()
    {
        RuleFor(x => x.UserId).EntityId();
    }
}
