using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Posts.Commands.Delete;

public class DeletePostCommandValidator : AbstractValidator<DeletePostCommand>
{
    public DeletePostCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotNull().NotEmpty()
            .WithMessage("Id is required")
            .MaximumLength(EntityConstraints.IdLength)
            .WithMessage($"Id must not exceed {EntityConstraints.IdLength} characters");
    }
}
