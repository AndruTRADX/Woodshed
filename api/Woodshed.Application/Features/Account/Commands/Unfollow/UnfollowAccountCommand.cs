using MediatR;
using Woodshed.Application.Models.Response.Common;

namespace Woodshed.Application.Features.Account.Commands.Unfollow;

public class UnfollowAccountCommand : IRequest<ApiResponse<Unit>>
{
    public string TargetUserId { get; set; } = string.Empty;
}
