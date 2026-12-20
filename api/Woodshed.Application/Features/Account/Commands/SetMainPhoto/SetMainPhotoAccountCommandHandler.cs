using MediatR;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Models.Response.Common;

namespace Woodshed.Application.Features.Account.Commands.SetMainPhoto;

public class SetMainPhotoAccountCommandHandler(IUserAccessor userAccessor, IUserAccountService accountService) : IRequestHandler<SetMainPhotoAccountCommand, ApiResponse<Unit>>
{
    public async Task<ApiResponse<Unit>> Handle(SetMainPhotoAccountCommand request, CancellationToken cancellationToken)
    {
        var userId = userAccessor.GetUserId();

        await accountService.SetMainPhotoAsync(userId, request.PhotoId, cancellationToken);

        return new ApiResponse<Unit>();
    }
}
