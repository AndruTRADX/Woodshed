using MediatR;
using Microsoft.Extensions.Logging;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Photos;
using Woodshed.Application.Models.Response.Common;

namespace Woodshed.Application.Features.Account.Actions.RemovePhoto;

public class RemovePhotoAccountActionHandler(
    IUserAccessor userAccessor,
    IUserAccountService accountService,
    IPhotoService photoService,
    ILogger<RemovePhotoAccountActionHandler> logger) : IRequestHandler<RemovePhotoAccountAction, ApiResponse<Unit>>
{
    public async Task<ApiResponse<Unit>> Handle(RemovePhotoAccountAction request, CancellationToken cancellationToken)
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
