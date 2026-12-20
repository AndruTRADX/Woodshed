using Woodshed.Application.Models.Photos;

namespace Woodshed.Application.Contracts.Photos;

public interface IImageInspector
{
    ImageDimensions? GetDimensions(Stream stream);
}
