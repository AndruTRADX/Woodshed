namespace Woodshed.Domain.Constraints;

public static class UserConstraints
{
    public const int NickNameMinLength = 3;
    public const int NickNameMaxLength = 64;
    public const int NameMaxLength = 155;
    public const int LastNameMaxLength = 155;
    public const int BiographyMaxLength = 1024;
    public const int ImageUrlMaxLength = PhotoConstraints.UrlMaxLength;
}
