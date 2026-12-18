using FluentValidation;
using Woodshed.Domain.Common;

namespace Woodshed.Application.Exceptions;

public static class ExpectedExceptions
{
    public static bool IsExpected(this Exception exception) => exception is
        ValidationException or
        DomainException or
        BadRequestException or
        NotFoundException or
        ForbiddenException or
        UnauthorizedException;
}
