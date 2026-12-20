using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.Posts.Commands.Delete;

public class DeletePostCommandValidator : AbstractValidator<DeletePostCommand>
{
    public DeletePostCommandValidator()
    {
        RuleFor(x => x.Id).EntityId();
    }
}
