using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.UserInstruments.Commands.Update;

public class UpdateUserInstrumentCommandValidator : AbstractValidator<UpdateUserInstrumentCommand>
{
    public UpdateUserInstrumentCommandValidator()
    {
        RuleFor(x => x.InstrumentId)
            .NotNull().NotEmpty()
            .WithMessage("InstrumentId is required")
            .MaximumLength(EntityConstraints.IdLength)
            .WithMessage($"InstrumentId must not exceed {EntityConstraints.IdLength} characters");

        RuleFor(x => x.Request.ProficiencyId)
            .IsInEnum()
            .WithMessage("ProficiencyId is required");

        RuleFor(x => x.Request.StartedPlayingAt)
            .NotEmpty()
            .LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date cannot be greater than today");
    }
}
