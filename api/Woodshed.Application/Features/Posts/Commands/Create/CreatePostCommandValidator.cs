using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.Posts.Commands.Create;

public class CreatePostCommandValidator : AbstractValidator<CreatePostCommand>
{
    public CreatePostCommandValidator()
    {
        RuleFor(x => x.Request.Content).PostContent();
    }
}
