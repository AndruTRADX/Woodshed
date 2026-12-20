using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.Account.Commands.SetMainPhoto;

public class SetMainPhotoAccountCommandValidator : AbstractValidator<SetMainPhotoAccountCommand>
{
    public SetMainPhotoAccountCommandValidator()
    {
        RuleFor(x => x.PhotoId).EntityId();
    }
}