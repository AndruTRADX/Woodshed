using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Posts.Commands.Create;

public class CreatePostCommandValidator : AbstractValidator<CreatePostCommand>
{
    public CreatePostCommandValidator()
    {
        RuleFor(x => x.Request.Content)
            .NotNull().NotEmpty()
            .MinimumLength(PostConstraints.ContentMinLength)
            .WithMessage($"Content is required and must have at least {PostConstraints.ContentMinLength} characters")
            .MaximumLength(PostConstraints.ContentMaxLength)
            .WithMessage($"Content must not exceed {PostConstraints.ContentMaxLength} characters");
    }
}
