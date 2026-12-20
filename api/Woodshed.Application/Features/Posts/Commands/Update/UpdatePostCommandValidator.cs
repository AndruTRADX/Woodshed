using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Posts.Commands.Update;

public class UpdatePostCommandValidator : AbstractValidator<UpdatePostCommand>
{
    public UpdatePostCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotNull().NotEmpty()
            .WithMessage("Id is required")
            .MaximumLength(EntityConstraints.IdLength)
            .WithMessage($"Id must not exceed {EntityConstraints.IdLength} characters");

        RuleFor(x => x.Request.Content)
            .NotNull().NotEmpty()
            .MinimumLength(PostConstraints.ContentMinLength)
            .WithMessage($"Content is required and must have at least {PostConstraints.ContentMinLength} characters")
            .MaximumLength(PostConstraints.ContentMaxLength)
            .WithMessage($"Content must not exceed {PostConstraints.ContentMaxLength} characters");
    }
}
