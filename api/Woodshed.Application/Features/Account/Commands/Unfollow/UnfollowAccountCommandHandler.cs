using MediatR;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Models.Response.Common;

namespace Woodshed.Application.Features.Account.Commands.Unfollow;

public class UnfollowAccountCommandHandler(IUserAccessor userAccessor, IUserAccountService userAccountService) : IRequestHandler<UnfollowAccountCommand, ApiResponse<Unit>>
{
    public async Task<ApiResponse<Unit>> Handle(UnfollowAccountCommand request, CancellationToken cancellationToken)
    {
        var userId = userAccessor.GetUserId();

        await userAccountService.UnfollowAsync(userId, request.TargetUserId, cancellationToken);

        return new ApiResponse<Unit>();
    }
}