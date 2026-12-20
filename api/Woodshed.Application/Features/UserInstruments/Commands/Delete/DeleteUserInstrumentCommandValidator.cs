using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.UserInstruments.Commands.Delete;

public class DeleteUserInstrumentCommandValidator : AbstractValidator<DeleteUserInstrumentCommand>
{
    public DeleteUserInstrumentCommandValidator()
    {
        RuleFor(x => x.InstrumentId).EntityId();
    }
}
