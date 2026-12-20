using FluentValidation;
using Woodshed.Application.Validation;
using Woodshed.Application.Specifications;

namespace Woodshed.Application.Features.Account.Queries.GetPagedPhotos;

public class GetPagedAccountPhotosQueryValidator : SpecificationParamsValidator<GetPagedAccountPhotosQuery>
{
    public GetPagedAccountPhotosQueryValidator()
    {
        RuleFor(x => x.UserId).EntityId();
    }
}
