using FluentValidation;
using Microsoft.AspNetCore.Http;
using SkiaSharp;
using Woodshed.Application.Constants.Limits;

namespace Woodshed.Application.Features.Account.Commands.AddPhoto;

public class AddPhotoAccountCommandValidator : AbstractValidator<AddPhotoAccountCommand>
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/webp"];

    public AddPhotoAccountCommandValidator()
    {
        RuleFor(x => x.Request.File)
            .NotNull()
            .WithMessage("A file is required.");

        When(x => x.Request.File is not null, () =>
        {
            RuleFor(x => x.Request.File.Length)
                .GreaterThan(0).WithMessage("File is empty.")
                .LessThanOrEqualTo(UploadLimits.MaxPhotoBytes)
                .WithMessage($"File size must not be over {UploadLimits.MaxPhotoBytes / 1024 / 1024} MB.");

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
                && info.Width <= UploadLimits.MaxPhotoDimensionPx
                && info.Height <= UploadLimits.MaxPhotoDimensionPx;
        }
        catch
        {
            return false;
        }
    }
}
