using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.PostComments.Commands.Update;

public class UpdatePostCommentCommandValidator : AbstractValidator<UpdatePostCommentCommand>
{
    public UpdatePostCommentCommandValidator()
    {
        RuleFor(x => x.PostId)
            .NotNull().NotEmpty()
            .WithMessage("PostId is required")
            .Length(EntityConstraints.IdLength)
            .WithMessage($"PostId must be {EntityConstraints.IdLength} characters");

        RuleFor(x => x.CommentId)
            .NotNull().NotEmpty()
            .WithMessage("CommentId is required")
            .Length(EntityConstraints.IdLength)
            .WithMessage($"CommentId must be {EntityConstraints.IdLength} characters");

        RuleFor(x => x.Request.Content)
            .NotNull().NotEmpty()
            .WithMessage("Content is required")
            .MaximumLength(PostCommentConstraints.ContentMaxLength)
            .WithMessage($"Content must not exceed {PostCommentConstraints.ContentMaxLength} characters");
    }
}