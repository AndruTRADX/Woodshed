using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.UserInstruments.Queries.GetByUserId;

public class GetUserInstrumentsQueryValidator : AbstractValidator<GetUserInstrumentsQuery>
{
    public GetUserInstrumentsQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotNull().NotEmpty()
            .WithMessage("Id is required")
            .MaximumLength(EntityConstraints.IdLength)
            .WithMessage($"Id must not exceed {EntityConstraints.IdLength} characters");
    }
}
