using Woodshed.Application.Specifications;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.PostLikes.Queries.GetPaged;

public class GetPagedPostLikeQueryValidator : SpecificationParamsValidator<GetPagedPostLikeQuery>
{
    public GetPagedPostLikeQueryValidator()
    {
        RuleFor(x => x.PostId).EntityId();
    }
}