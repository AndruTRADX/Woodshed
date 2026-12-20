using SkiaSharp;
using Woodshed.Application.Contracts.Photos;
using Woodshed.Application.Models.Photos;

namespace Woodshed.Infrastructure.Services;

public class SkiaImageInspector : IImageInspector
{
    public ImageDimensions? GetDimensions(Stream stream)
    {
        try
        {
            using var codec = SKCodec.Create(stream);

            return codec is null ? null : new ImageDimensions(codec.Info.Width, codec.Info.Height);
        }
        catch
        {
            return null;
        }
    }
}
