using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Instruments.Queries.GetById;

public class GetInstrumentByIdQueryValidator : AbstractValidator<GetInstrumentByIdQuery>
{
    public GetInstrumentByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotNull().NotEmpty()
            .WithMessage("Id is required")
            .MaximumLength(EntityConstraints.IdLength)
            .WithMessage($"Id must not exceed {EntityConstraints.IdLength} characters");
    }
}
