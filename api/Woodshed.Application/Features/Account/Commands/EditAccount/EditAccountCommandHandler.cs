using MediatR;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Models.Response.Identity;

namespace Woodshed.Application.Features.Account.Commands.EditAccount;

public class EditAccountCommandHandler(IUserAccessor userAccessor, IUserAccountService userAccountService) : IRequestHandler<EditAccountCommand, ApiResponse<UserAccountResponse>>
{
    public async Task<ApiResponse<UserAccountResponse>> Handle(EditAccountCommand request, CancellationToken cancellationToken)
    {
        var userId = userAccessor.GetUserId();

        var account = await userAccountService.EditAccountAsync(
            userId,
            request.Request.NickName,
            request.Request.Name,
            request.Request.LastName,
            request.Request.Biography,
            cancellationToken);

        return new ApiResponse<UserAccountResponse>(account);
    }
}
