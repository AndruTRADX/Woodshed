using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Woodshed.Domain.Constraints;
using Woodshed.Domain.Exceptions;

namespace Woodshed.Domain.Identity;

public class ApplicationUser : IdentityUser
{
    [Column("nick_name")]
    [MinLength(UserConstraints.NickNameMinLength)]
    [MaxLength(UserConstraints.NickNameMaxLength)]
    public string NickName { get; private set; } = string.Empty;

    [Column("name")]
    [MaxLength(UserConstraints.NameMaxLength)]
    public string Name { get; private set; } = string.Empty;

    [Column("last_name")]
    [MaxLength(UserConstraints.LastNameMaxLength)]
    public string LastName { get; private set; } = string.Empty;

    [Column("biography")]
    [MaxLength(UserConstraints.BiographyMaxLength)]
    public string Biography { get; private set; } = string.Empty;

    [Column("image_url")]
    [MaxLength(UserConstraints.ImageUrlMaxLength)]
    public string ImageUrl { get; private set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public List<Photo> Photos { get; private set; } = [];
    public List<UserInstrument> UserInstruments { get; private set; } = [];
    public List<UserFollower> Followers { get; private set; } = [];
    public List<UserFollower> Following { get; private set; } = [];
    public List<Post> Posts { get; private set; } = [];
    public List<PostLike> PostLikes { get; private set; } = [];
    public List<PostComment> PostComments { get; private set; } = [];

    public static ApplicationUser Create(string email, string nickName, string? name, string? lastName, string? biography) => new()
    {
        Email = email,
        UserName = email,
        NickName = nickName,
        Name = name ?? string.Empty,
        LastName = lastName ?? string.Empty,
        Biography = biography ?? string.Empty,
    };

    public void EditAccount(string nickName, string? name, string? lastName, string? biography)
    {
        NickName = nickName;
        Name = name ?? string.Empty;
        LastName = lastName ?? string.Empty;
        Biography = biography ?? string.Empty;
    }

    public Photo AddPhoto(string url, string publicId)
    {
        var photo = Photo.Create(Id, url, publicId);

        Photos.Add(photo);

        if (string.IsNullOrWhiteSpace(ImageUrl))
            ImageUrl = photo.Url;

        return photo;
    }

    public Photo RemovePhoto(string photoId)
    {
        var photo = Photos.Find(p => p.Id == photoId)
            ?? throw new DomainNotFoundException("Photo not found for this user.");

        if (photo.Url == ImageUrl)
            throw new DomainException("Cannot delete main photo.");

        Photos.Remove(photo);

        return photo;
    }

    public Photo SetMainPhoto(string photoId)
    {
        var photo = Photos.Find(p => p.Id == photoId)
            ?? throw new DomainNotFoundException("Photo not found for this user.");

        if (photo.Url != ImageUrl)
            ImageUrl = photo.Url;
        else
            throw new DomainException("This is already the main photo.");

        return photo;
    }

    public UserFollower Follow(ApplicationUser target)
    {
        if (target.Id == Id)
            throw new DomainException("You cannot follow yourself.");

        var alreadyFollowing = Following.Any(x => x.FolloweeId == target.Id);
        if (alreadyFollowing)
            throw new DomainException("You are already following this user.");

        var follow = UserFollower.Create(Id, target.Id);

        Following.Add(follow);

        return follow;
    }

    public void Unfollow(ApplicationUser target)
    {
        var follow = Following.Find(x => x.FolloweeId == target.Id)
            ?? throw new DomainNotFoundException("You are not following this user.");

        Following.Remove(follow);
    }
}
