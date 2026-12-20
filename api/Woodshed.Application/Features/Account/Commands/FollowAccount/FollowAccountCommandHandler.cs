using MediatR;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Models.Response.Common;

namespace Woodshed.Application.Features.Account.Commands.FollowAccount;

public class FollowAccountCommandHandler(IUserAccessor userAccessor, IUserAccountService accountService) : IRequestHandler<FollowAccountCommand, ApiResponse<Unit>>
{
    public async Task<ApiResponse<Unit>> Handle(FollowAccountCommand request, CancellationToken cancellationToken)
    {
        var userId = userAccessor.GetUserId();

        await accountService.FollowAsync(userId, request.TargetUserId, cancellationToken);

        return new ApiResponse<Unit>();
    }
}
