using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Woodshed.Domain.Common;
using Woodshed.Domain.Constraints;
using Woodshed.Domain.Identity;

namespace Woodshed.Domain;

[Table("tb_post_like")]
public class PostLike : BaseDomainModel
{
    private PostLike() { }

    [Column("post_id")]
    [MaxLength(EntityConstraints.IdLength)]
    public string PostId { get; private set; } = string.Empty;

    [Column("user_id")]
    [MaxLength(EntityConstraints.IdLength)]
    public string UserId { get; private set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public Post Post { get; private set; } = null!;
    public ApplicationUser User { get; private set; } = null!;

    internal static PostLike Create(string postId, string userId) => new()
    {
        PostId = postId,
        UserId = userId,
    };
}
