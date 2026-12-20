using System;
using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.PostLikes.Commands.Delete;

public class DeletePostLikeCommandValidator : AbstractValidator<DeletePostLikeCommand>
{
    public DeletePostLikeCommandValidator()
    {
        RuleFor(x => x.PostId)
            .NotNull().NotEmpty()
            .WithMessage("PostId is required")
            .MaximumLength(EntityConstraints.IdLength)
            .WithMessage($"PostId must not exceed {EntityConstraints.IdLength} characters");
    }
}
