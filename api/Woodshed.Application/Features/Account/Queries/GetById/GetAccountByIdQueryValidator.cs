using FluentValidation;
using Woodshed.Domain.Constraints;

namespace Woodshed.Application.Features.Account.Queries.GetById;

public class GetAccountByIdQueryValidator : AbstractValidator<GetAccountByIdQuery>
{
    public GetAccountByIdQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotNull()
            .NotEmpty()
            .WithMessage("UserId is Required.")
            .Length(EntityConstraints.IdLength)
            .WithMessage($"UserId must be {EntityConstraints.IdLength} characters");
    }
}
