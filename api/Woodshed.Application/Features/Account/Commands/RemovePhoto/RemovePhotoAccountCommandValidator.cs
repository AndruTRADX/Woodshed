using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.Account.Commands.RemovePhoto;

public class RemovePhotoAccountCommandValidator : AbstractValidator<RemovePhotoAccountCommand>
{
    public RemovePhotoAccountCommandValidator()
    {
        RuleFor(x => x.PhotoId).EntityId();
    }
}
