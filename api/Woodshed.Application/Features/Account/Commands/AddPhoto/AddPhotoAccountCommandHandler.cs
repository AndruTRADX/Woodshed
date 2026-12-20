using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Photos;
using Woodshed.Application.Exceptions;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Models.Response.Photos;
using Woodshed.Domain;

namespace Woodshed.Application.Features.Account.Commands.AddPhoto;

public class AddPhotoAccountCommandHandler(
    IUserAccessor userAccessor,
    IUserAccountService accountService,
    IPhotoService photoService,
    IMapper mapper,
    ILogger<AddPhotoAccountCommandHandler> logger) : IRequestHandler<AddPhotoAccountCommand, ApiResponse<PhotoResponse>>
{
    public async Task<ApiResponse<PhotoResponse>> Handle(AddPhotoAccountCommand request, CancellationToken cancellationToken)
    {
        var userId = userAccessor.GetUserId();

        var uploadResults = await photoService.UploadPhoto(request.Request.File, cancellationToken)
            ?? throw new BadRequestException("Failed to upload photo");

        Photo photo;

        try
        {
            photo = await accountService.AddPhotoAsync(userId, uploadResults.Url, uploadResults.PublicId, cancellationToken);
        }
        catch
        {
            await TryDeleteUploadedPhotoAsync(uploadResults.PublicId);
            throw;
        }

        var response = mapper.Map<PhotoResponse>(photo);
        return new ApiResponse<PhotoResponse>(response);
    }

    private async Task TryDeleteUploadedPhotoAsync(string publicId)
    {
        try
        {
            await photoService.DeletePhoto(publicId);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Saving the photo failed and the uploaded file {PublicId} could not be deleted from Cloudinary", publicId);
        }
    }
}
