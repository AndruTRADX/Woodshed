using Woodshed.Application.Models.Files;
using Woodshed.Application.Models.Videos;

namespace Woodshed.Application.Contracts.Videos;

public interface IVideoService
{
    Task<VideoUploadResults?> UploadVideo(FileUpload file, CancellationToken cancellationToken = default);
    Task<string> DeleteVideo(string publicId);
}