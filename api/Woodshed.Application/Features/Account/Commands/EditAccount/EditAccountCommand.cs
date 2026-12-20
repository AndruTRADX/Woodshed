using MediatR;
using Woodshed.Application.Models.Request.Account;
using Woodshed.Application.Models.Response.Account;
using Woodshed.Application.Models.Response.Common;

namespace Woodshed.Application.Features.Account.Commands.EditAccount;

public class EditAccountCommand : IRequest<ApiResponse<UserAccountResponse>>
{
    public required EditAccountRequest Request { get; set; }
}
