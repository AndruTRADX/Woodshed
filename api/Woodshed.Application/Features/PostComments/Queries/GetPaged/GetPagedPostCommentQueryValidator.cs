using FluentValidation;
using Woodshed.Domain.Constraints;
using Woodshed.Application.Specifications;

namespace Woodshed.Application.Features.PostComments.Queries.GetPaged;

public class GetPagedPostCommentQueryValidator : SpecificationParamsValidator<GetPagedPostCommentQuery>
{
    public GetPagedPostCommentQueryValidator()
    {
        RuleFor(x => x.PostId)
            .NotNull().NotEmpty()
            .WithMessage("PostId is required")
            .MaximumLength(EntityConstraints.IdLength)
            .WithMessage($"PostId must not exceed {EntityConstraints.IdLength} characters");
    }
}
