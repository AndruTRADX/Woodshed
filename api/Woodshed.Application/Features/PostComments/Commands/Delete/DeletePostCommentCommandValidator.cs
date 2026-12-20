using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.PostComments.Commands.Delete;

public class DeletePostCommentCommandValidator : AbstractValidator<DeletePostCommentCommand>
{
    public DeletePostCommentCommandValidator()
    {
        RuleFor(x => x.PostId).EntityId();

        RuleFor(x => x.CommentId).EntityId();
    }
}