using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.PostLikes.Commands.Create;

public class CreatePostLikeCommandValidator : AbstractValidator<CreatePostLikeCommand>
{
    public CreatePostLikeCommandValidator()
    {
        RuleFor(x => x.PostId)
            .NotNull().NotEmpty()
            .WithMessage("PostId is required")
            .MaximumLength(EntityConstraints.IdLength)
            .WithMessage($"PostId must not exceed {EntityConstraints.IdLength} characters");
    }
}