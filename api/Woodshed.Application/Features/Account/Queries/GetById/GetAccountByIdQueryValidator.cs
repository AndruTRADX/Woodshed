using FluentValidation;
using Woodshed.Application.Validation;

namespace Woodshed.Application.Features.Account.Queries.GetById;

public class GetAccountByIdQueryValidator : AbstractValidator<GetAccountByIdQuery>
{
    public GetAccountByIdQueryValidator()
    {
        RuleFor(x => x.UserId).EntityId();
    }
}
