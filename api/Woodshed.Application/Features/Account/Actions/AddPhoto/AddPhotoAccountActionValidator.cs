using FluentValidation;
using Microsoft.AspNetCore.Http;
using SkiaSharp;

namespace Woodshed.Application.Features.Account.Actions.AddPhoto;

public class AddPhotoAccountActionValidator : AbstractValidator<AddPhotoAccountAction>
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/webp"];
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;
    private const int MaxDimensionPx = 4096;

    public AddPhotoAccountActionValidator()
    {
        RuleFor(x => x.Request.File)
            .NotNull()
            .WithMessage("A file is required.");

        When(x => x.Request.File is not null, () =>
        {
            RuleFor(x => x.Request.File.Length)
                .GreaterThan(0).WithMessage("File is empty.")
                .LessThanOrEqualTo(MaxFileSizeBytes)
                .WithMessage($"File size must not be over {MaxFileSizeBytes / 1024 / 1024} MB.");

            RuleFor(x => x.Request.File.FileName)
                .Must(name => AllowedExtensions.Contains(Path.GetExtension(name).ToLowerInvariant()))
                .WithMessage("Only JPG, PNG o WEBP files are allowed.");

            RuleFor(x => x.Request.File.ContentType)
                .Must(ct => AllowedContentTypes.Contains(ct.ToLowerInvariant()))
                .WithMessage("Kind of content not allowed.");

            RuleFor(x => x.Request.File)
                .Must(IsValidImage)
                .WithMessage("File is not an image or is corrupted.");
        });
    }

    private static bool IsValidImage(IFormFile file)
    {
        try
        {
            using var stream = file.OpenReadStream();
            using var codec = SKCodec.Create(stream);

            if (codec is null) return false;

            var info = codec.Info;

            return info.Width > 0
                && info.Height > 0
                && info.Width <= MaxDimensionPx
                && info.Height <= MaxDimensionPx;
        }
        catch
        {
            return false;
        }
    }
}
