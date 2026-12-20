using Woodshed.Application.Models.Response.Account;
using Woodshed.Domain;

namespace Woodshed.Application.Contracts.Identity;

public interface IUserAccountService
{
    Task<UserAccountResponse> GetUserAccount(string userId, string? currentUserId, CancellationToken cancellationToken = default);
    Task<UserAccountResponse> EditAccountAsync(
        string userId, 
        string nickName, string? name, string? lastName, string? biography,
        CancellationToken cancellationToken = default);
    Task<Photo> AddPhotoAsync(string userId, string url, string publicId, CancellationToken cancellationToken = default);
    Task<Photo> RemovePhotoAsync(string userId, string photoId, CancellationToken cancellationToken = default);
    Task SetMainPhotoAsync(string userId, string photoId, CancellationToken cancellationToken = default);
    Task FollowAsync(string userId, string targetUserId, CancellationToken cancellationToken = default);
    Task UnfollowAsync(string userId, string targetUserId, CancellationToken cancellationToken = default);
    
}
