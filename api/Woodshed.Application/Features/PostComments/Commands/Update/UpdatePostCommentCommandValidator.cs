using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.PostComments.Commands.Update;

public class UpdatePostCommentCommandValidator : AbstractValidator<UpdatePostCommentCommand>
{
    public UpdatePostCommentCommandValidator()
    {
        RuleFor(x => x.PostId).EntityId();

        RuleFor(x => x.CommentId).EntityId();

        RuleFor(x => x.Request.Content).CommentContent();
    }
}