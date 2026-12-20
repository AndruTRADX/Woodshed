using FluentValidation;
using Woodshed.Application.Constants.Limits;
using Woodshed.Application.Contracts.Photos;
using Woodshed.Application.Models.Files;
using Woodshed.Application.Models.Photos;

namespace Woodshed.Application.Features.Account.Commands.AddPhoto;

public class AddPhotoAccountCommandValidator : AbstractValidator<AddPhotoAccountCommand>
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/webp"];

    private readonly IImageInspector _imageInspector;

    public AddPhotoAccountCommandValidator(IImageInspector imageInspector)
    {
        _imageInspector = imageInspector;

        RuleFor(x => x.File)
            .NotNull()
            .WithMessage("A file is required.");

        When(x => x.File is not null, () =>
        {
            RuleFor(x => x.File!.Length)
                .GreaterThan(0).WithMessage("File is empty.")
                .LessThanOrEqualTo(UploadLimits.MaxPhotoBytes)
                .WithMessage($"File size must not be over {UploadLimits.MaxPhotoBytes / 1024 / 1024} MB.");

            RuleFor(x => x.File!.FileName)
                .Must(name => AllowedExtensions.Contains(Path.GetExtension(name).ToLowerInvariant()))
                .WithMessage("Only JPG, PNG o WEBP files are allowed.");

            RuleFor(x => x.File!.ContentType)
                .Must(ct => AllowedContentTypes.Contains(ct.ToLowerInvariant()))
                .WithMessage("Kind of content not allowed.");

            RuleFor(x => x.File!)
                .Cascade(CascadeMode.Stop)
                .Must(file => GetDimensions(file) is not null)
                .WithMessage("File is not an image or is corrupted.")
                .Must(file => GetDimensions(file) is { } dimensions
                    && dimensions.Width <= UploadLimits.MaxPhotoDimensionPx
                    && dimensions.Height <= UploadLimits.MaxPhotoDimensionPx)
                .WithMessage($"Image must not exceed {UploadLimits.MaxPhotoDimensionPx} x {UploadLimits.MaxPhotoDimensionPx} pixels.");
        });
    }

    private ImageDimensions? GetDimensions(FileUpload file)
    {
        using var stream = file.OpenReadStream();

        return _imageInspector.GetDimensions(stream) is { Width: > 0, Height: > 0 } dimensions ? dimensions : null;
    }
}
