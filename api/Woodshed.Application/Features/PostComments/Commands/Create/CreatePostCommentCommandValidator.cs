using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.PostComments.Commands.Create;

public class CreatePostCommentCommandValidator : AbstractValidator<CreatePostCommentCommand>
{
    public CreatePostCommentCommandValidator()
    {
        RuleFor(x => x.PostId).EntityId();

        RuleFor(x => x.Request.Content).CommentContent();
    }
}
