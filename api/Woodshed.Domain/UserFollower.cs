using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Woodshed.Domain.Common;
using Woodshed.Domain.Constraints;
using Woodshed.Domain.Identity;

namespace Woodshed.Domain;

[Table("tb_user_follower")]
public class UserFollower : BaseDomainModel
{
    private UserFollower() { }

    [Column("follower_id")]
    [MaxLength(EntityConstraints.IdLength)]
    public string FollowerId { get; private set; } = string.Empty;

    [Column("followee_id")]
    [MaxLength(EntityConstraints.IdLength)]
    public string FolloweeId { get; private set; } = string.Empty;

    [Column("followed_at")]
    public DateTime FollowedAt { get; private set; } = DateTime.UtcNow;

    public ApplicationUser Follower { get; private set; } = null!; // Observer
    public ApplicationUser Followee { get; private set; } = null!; // Target

    internal static UserFollower Create(string followerId, string followeeId) => new()
    {
        FollowerId = followerId,
        FolloweeId = followeeId,
    };
}
