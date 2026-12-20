using System;
using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.PostLikes.Commands.Delete;

public class DeletePostLikeCommandValidator : AbstractValidator<DeletePostLikeCommand>
{
    public DeletePostLikeCommandValidator()
    {
        RuleFor(x => x.PostId).EntityId();
    }
}
