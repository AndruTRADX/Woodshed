using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Posts.Queries.GetById;

public class GetPostByIdQueryValidator : AbstractValidator<GetPostByIdQuery>
{
    public GetPostByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotNull().NotEmpty()
            .WithMessage("Id is required")
            .MaximumLength(EntityConstraints.IdLength)
            .WithMessage($"Id must not exceed {EntityConstraints.IdLength} characters");
    }
}
