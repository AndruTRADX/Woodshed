using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.Posts.Queries.GetById;

public class GetPostByIdQueryValidator : AbstractValidator<GetPostByIdQuery>
{
    public GetPostByIdQueryValidator()
    {
        RuleFor(x => x.Id).EntityId();
    }
}
