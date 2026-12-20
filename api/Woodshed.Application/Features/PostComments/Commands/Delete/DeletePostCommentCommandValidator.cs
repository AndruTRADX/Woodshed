using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.PostComments.Commands.Delete;

public class DeletePostCommentCommandValidator : AbstractValidator<DeletePostCommentCommand>
{
    public DeletePostCommentCommandValidator()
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
    }
}