using FluentValidation;
using Woodshed.Application.Validation;
using Woodshed.Application.Specifications;

namespace Woodshed.Application.Features.PostComments.Queries.GetPaged;

public class GetPagedPostCommentQueryValidator : SpecificationParamsValidator<GetPagedPostCommentQuery>
{
    public GetPagedPostCommentQueryValidator()
    {
        RuleFor(x => x.PostId).EntityId();
    }
}
