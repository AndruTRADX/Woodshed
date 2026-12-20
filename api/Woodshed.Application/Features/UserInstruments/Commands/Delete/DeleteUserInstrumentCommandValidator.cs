using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.UserInstruments.Commands.Delete;

public class DeleteUserInstrumentCommandValidator : AbstractValidator<DeleteUserInstrumentCommand>
{
    public DeleteUserInstrumentCommandValidator()
    {
        RuleFor(x => x.InstrumentId)
            .NotNull().NotEmpty()
            .WithMessage("InstrumentId is required")
            .MaximumLength(EntityConstraints.IdLength)
            .WithMessage($"InstrumentId must not exceed {EntityConstraints.IdLength} characters");
    }
}
