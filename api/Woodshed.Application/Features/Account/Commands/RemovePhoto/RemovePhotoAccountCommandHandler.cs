using MediatR;
using Microsoft.Extensions.Logging;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Photos;
using Woodshed.Application.Models.Response.Common;

namespace Woodshed.Application.Features.Account.Commands.RemovePhoto;

public class RemovePhotoAccountCommandHandler(
    IUserAccessor userAccessor,
    IUserAccountService accountService,
    IPhotoService photoService,
    ILogger<RemovePhotoAccountCommandHandler> logger) : IRequestHandler<RemovePhotoAccountCommand, ApiResponse<Unit>>
{
    public async Task<ApiResponse<Unit>> Handle(RemovePhotoAccountCommand request, CancellationToken cancellationToken)
    {
        var userId = userAccessor.GetUserId();

        var photo = await accountService.RemovePhotoAsync(userId, request.PhotoId, cancellationToken);

        try
        {
            await photoService.DeletePhoto(photo.PublicId);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Photo {PhotoId} was removed but its file {PublicId} could not be deleted from Cloudinary", photo.Id, photo.PublicId);
        }

        return new ApiResponse<Unit>();
    }
}
