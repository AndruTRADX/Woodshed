using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;
using SkiaSharp;
using Woodshed.Application.Contracts.Photos;
using Woodshed.Application.Models.Files;
using Woodshed.Application.Models.Photos;
using Woodshed.Infrastructure.Options;

namespace Woodshed.Infrastructure.Services;

public class PhotoService : IPhotoService
{
    private const int MaxStoredDimensionPx = 2048;
    private const int WebpQuality = 85;

    private readonly Cloudinary _cloudinary;
    private readonly CloudinarySettings _cloudinarySettings;

    public PhotoService(IOptions<CloudinarySettings> config)
    {
        _cloudinarySettings = config.Value;

        var account = new Account(
            _cloudinarySettings.CloudName,
            _cloudinarySettings.ApiKey,
            _cloudinarySettings.ApiSecret
        );

        _cloudinary = new Cloudinary(account);
    }

    public async Task<string> DeletePhoto(string publicId)
    {
        var deleteParams = new DeletionParams(publicId);
        var result = await _cloudinary.DestroyAsync(deleteParams);

        if (result.Error != null)
        {
            throw new InvalidOperationException(result.Error.Message);
        }

        return result.Result;
    }

    public async Task<PhotoUploadResults?> UploadPhoto(FileUpload file, CancellationToken cancellationToken = default)
    {
        if (file.Length == 0)
        {
            return null;
        }

        await using var originalStream = file.OpenReadStream();
        await using var reEncodedStream = ReEncodeAsWebp(originalStream);

        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription($"{Guid.NewGuid()}.webp", reEncodedStream),
            Folder = "Woodshed",
            Format = "webp"
        };

        var uploadResults = await _cloudinary.UploadAsync(uploadParams, cancellationToken);

        if (uploadResults.Error != null)
        {
            throw new InvalidOperationException(uploadResults.Error.Message);
        }

        return new PhotoUploadResults
        {
            PublicId = uploadResults.PublicId,
            Url = uploadResults.SecureUrl.AbsoluteUri
        };
    }

    private static MemoryStream ReEncodeAsWebp(Stream source)
    {
        using var codec = SKCodec.Create(source)
            ?? throw new InvalidOperationException("The file is not a supported image");

        using var decoded = SKBitmap.Decode(codec)
            ?? throw new InvalidOperationException("The image could not be decoded");
        using var oriented = AutoOrient(decoded, codec.EncodedOrigin);
        using var resized = ResizeToFit(oriented, MaxStoredDimensionPx);
        using var image = SKImage.FromBitmap(resized);
        using var data = image.Encode(SKEncodedImageFormat.Webp, WebpQuality);

        var output = new MemoryStream();
        data.SaveTo(output);
        output.Position = 0;

        return output;
    }

    private static SKBitmap AutoOrient(SKBitmap bitmap, SKEncodedOrigin origin)
    {
        var swapsSides = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop
            or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;

        var width = swapsSides ? bitmap.Height : bitmap.Width;
        var height = swapsSides ? bitmap.Width : bitmap.Height;

        var oriented = new SKBitmap(bitmap.Info.WithSize(width, height));

        using var canvas = new SKCanvas(oriented);

        switch (origin)
        {
            case SKEncodedOrigin.TopRight:
                canvas.Translate(width, 0);
                canvas.Scale(-1, 1);
                break;
            case SKEncodedOrigin.BottomRight:
                canvas.Translate(width, height);
                canvas.RotateDegrees(180);
                break;
            case SKEncodedOrigin.BottomLeft:
                canvas.Translate(0, height);
                canvas.Scale(1, -1);
                break;
            case SKEncodedOrigin.LeftTop:
                canvas.Scale(-1, 1);
                canvas.RotateDegrees(90);
                break;
            case SKEncodedOrigin.RightTop:
                canvas.Translate(width, 0);
                canvas.RotateDegrees(90);
                break;
            case SKEncodedOrigin.RightBottom:
                canvas.Translate(width, height);
                canvas.Scale(-1, 1);
                canvas.RotateDegrees(-90);
                break;
            case SKEncodedOrigin.LeftBottom:
                canvas.Translate(0, height);
                canvas.RotateDegrees(-90);
                break;
        }

        canvas.DrawBitmap(bitmap, 0, 0, SKSamplingOptions.Default);

        return oriented;
    }

    private static SKBitmap ResizeToFit(SKBitmap bitmap, int maxDimension)
    {
        var scale = Math.Min(1f, (float)maxDimension / Math.Max(bitmap.Width, bitmap.Height));
        var width = Math.Max(1, (int)Math.Round(bitmap.Width * scale));
        var height = Math.Max(1, (int)Math.Round(bitmap.Height * scale));

        return bitmap.Resize(bitmap.Info.WithSize(width, height), new SKSamplingOptions(SKCubicResampler.Mitchell));
    }
}
