using FluentValidation;
using Woodshed.Application.Validation;
using Woodshed.Application.Specifications;

namespace Woodshed.Application.Features.Account.Queries.GetPagedFollowers;

public class GetPagedFollowersQueryValidator : SpecificationParamsValidator<GetPagedFollowersQuery>
{
    public GetPagedFollowersQueryValidator()
    {
        RuleFor(x => x.UserId).EntityId();
    }
}
