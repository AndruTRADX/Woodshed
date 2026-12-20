using FluentValidation;
using Woodshed.Application.Constants.Limits;
using Woodshed.Application.Specifications;

namespace Woodshed.Application.Validation;

public abstract class SpecificationParamsValidator<T> : AbstractValidator<T> where T : SpecificationParams
{
    protected SpecificationParamsValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThan(0)
            .WithMessage("PageIndex must be greater than 0");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, PagingLimits.MaxPageSize)
            .WithMessage($"PageSize must be between 1 and {PagingLimits.MaxPageSize}");

        RuleFor(x => x.Sort)
            .MaximumLength(126)
            .WithMessage("Sort must not exceed 126 characters");
    }
}