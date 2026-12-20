using MediatR;
using Woodshed.Application.Models.Response.Common;

namespace Woodshed.Application.Features.Account.Commands.SetMainPhoto;

public class SetMainPhotoAccountCommand : IRequest<ApiResponse<Unit>>
{
    public required string PhotoId { get; set; }
}
