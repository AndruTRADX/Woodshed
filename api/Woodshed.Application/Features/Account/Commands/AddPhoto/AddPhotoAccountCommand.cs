using MediatR;
using Woodshed.Application.Models.Files;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Models.Response.Photos;

namespace Woodshed.Application.Features.Account.Commands.AddPhoto;

public class AddPhotoAccountCommand : IRequest<ApiResponse<PhotoResponse>>
{
    public required FileUpload? File { get; set; }
}
