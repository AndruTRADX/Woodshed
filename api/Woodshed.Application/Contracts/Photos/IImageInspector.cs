namespace Woodshed.Application.Contracts.Photos;

public interface IImageInspector
{
    ImageDimensions? GetDimensions(Stream stream);
}

public sealed record ImageDimensions(int Width, int Height);
