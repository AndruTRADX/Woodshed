using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.PostComments.Commands.Create;

public class CreatePostCommentCommandValidator : AbstractValidator<CreatePostCommentCommand>
{
    public CreatePostCommentCommandValidator()
    {
        RuleFor(x => x.PostId)
            .NotNull().NotEmpty()
            .WithMessage("PostId is required")
            .MaximumLength(EntityConstraints.IdLength)
            .WithMessage($"PostId must not exceed {EntityConstraints.IdLength} characters");

        RuleFor(x => x.Request.Content)
            .NotNull().NotEmpty()
            .WithMessage("Content is required")
            .MaximumLength(PostCommentConstraints.ContentMaxLength)
            .WithMessage($"Content must not exceed {PostCommentConstraints.ContentMaxLength} characters");
    }
}
