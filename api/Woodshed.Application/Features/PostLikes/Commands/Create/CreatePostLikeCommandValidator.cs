using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.PostLikes.Commands.Create;

public class CreatePostLikeCommandValidator : AbstractValidator<CreatePostLikeCommand>
{
    public CreatePostLikeCommandValidator()
    {
        RuleFor(x => x.PostId).EntityId();
    }
}