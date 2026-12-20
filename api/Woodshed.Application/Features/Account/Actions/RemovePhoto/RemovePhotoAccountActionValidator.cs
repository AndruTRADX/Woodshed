using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Account.Actions.RemovePhoto;

public class RemovePhotoAccountActionValidator : AbstractValidator<RemovePhotoAccountAction>
{
    public RemovePhotoAccountActionValidator()
    {
        RuleFor(x => x.PhotoId)
            .NotNull()
            .NotEmpty()
            .WithMessage("PhotoId is Required.")
            .Length(EntityConstraints.IdLength)
            .WithMessage($"PhotoId must be {EntityConstraints.IdLength} characters");
    }
}
