using MediatR;
using Woodshed.Application.Models.Response.Common;

namespace Woodshed.Application.Features.Account.Commands.RemovePhoto;

public class RemovePhotoAccountCommand : IRequest<ApiResponse<Unit>>
{
    public required string PhotoId { get; set; }
}
