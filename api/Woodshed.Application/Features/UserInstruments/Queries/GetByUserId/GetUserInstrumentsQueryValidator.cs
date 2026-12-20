using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.UserInstruments.Queries.GetByUserId;

public class GetUserInstrumentsQueryValidator : AbstractValidator<GetUserInstrumentsQuery>
{
    public GetUserInstrumentsQueryValidator()
    {
        RuleFor(x => x.UserId).EntityId();
    }
}
