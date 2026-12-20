using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.Instruments.Queries.GetById;

public class GetInstrumentByIdQueryValidator : AbstractValidator<GetInstrumentByIdQuery>
{
    public GetInstrumentByIdQueryValidator()
    {
        RuleFor(x => x.Id).EntityId();
    }
}
