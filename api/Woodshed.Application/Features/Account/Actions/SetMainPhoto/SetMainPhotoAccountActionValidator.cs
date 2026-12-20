using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Account.Actions.SetMainPhoto;

public class SetMainPhotoAccountActionValidator : AbstractValidator<SetMainPhotoAccountAction>
{
    public SetMainPhotoAccountActionValidator()
    {
        RuleFor(x => x.PhotoId)
            .NotNull()
            .NotEmpty()
            .WithMessage("PhotoId is Required.")
            .Length(EntityConstraints.IdLength)
            .WithMessage($"PhotoId must be {EntityConstraints.IdLength} characters");
    }
}