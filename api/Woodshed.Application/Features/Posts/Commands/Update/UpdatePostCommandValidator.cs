using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.Posts.Commands.Update;

public class UpdatePostCommandValidator : AbstractValidator<UpdatePostCommand>
{
    public UpdatePostCommandValidator()
    {
        RuleFor(x => x.Id).EntityId();

        RuleFor(x => x.Request.Content).PostContent();
    }
}
