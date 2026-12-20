using Woodshed.Application.Models.Files;
using Woodshed.Application.Models.Photos;

namespace Woodshed.Application.Contracts.Photos;

public interface IPhotoService
{
    Task<PhotoUploadResults?> UploadPhoto(FileUpload file, CancellationToken cancellationToken = default);
    Task<string> DeletePhoto(string publicId);
}
