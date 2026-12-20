using FluentValidation;
using Woodshed.Domain.Constraints;
using Woodshed.Application.Specifications;

namespace Woodshed.Application.Features.Account.Queries.GetPagePhotos;

public class GetPagedAccountPhotosQueryValidator : SpecificationParamsValidator<GetPagedAccountPhotosQuery>
{
    public GetPagedAccountPhotosQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotNull()
            .NotEmpty()
            .WithMessage("UserId is Required.")
            .Length(EntityConstraints.IdLength)
            .WithMessage($"UserId must be {EntityConstraints.IdLength} characters");
    }
}
