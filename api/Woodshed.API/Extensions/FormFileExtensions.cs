using Woodshed.Application.Models.Files;

namespace Woodshed.API.Extensions;

public static class FormFileExtensions
{
    public static FileUpload ToFileUpload(this IFormFile file) =>
        new(file.FileName, file.ContentType, file.Length, file.OpenReadStream);
}
