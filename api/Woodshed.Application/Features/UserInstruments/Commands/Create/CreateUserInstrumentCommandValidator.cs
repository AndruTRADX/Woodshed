using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.UserInstruments.Commands.Create;

public class CreateUserInstrumentCommandValidator : AbstractValidator<CreateUserInstrumentCommand>
{
    public CreateUserInstrumentCommandValidator()
    {
        RuleFor(x => x.Request.InstrumentId).EntityId();

        RuleFor(x => x.Request.ProficiencyId)
            .IsInEnum()
            .WithMessage("ProficiencyId is required");

        RuleFor(x => x.Request.StartedPlayingAt)
            .NotEmpty()
            .LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date cannot be greater than today");
    }
}
