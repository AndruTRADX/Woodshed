using Woodshed.Application.Models.Files;
using Woodshed.Application.Models.Videos;

namespace Woodshed.Application.Contracts.Videos;

public interface IVideoService
{
    Task<VideoUploadResults?> UploadVideo(FileUpload file, CancellationToken cancellationToken);
    Task<string> DeleteVideo(string publicId);
}