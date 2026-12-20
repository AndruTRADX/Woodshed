namespace Woodshed.Application.Models.Files;

public sealed record FileUpload(string FileName, string ContentType, long Length, Func<Stream> OpenReadStream);
