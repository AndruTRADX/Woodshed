using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Woodshed.Domain.Common;
using Woodshed.Domain.Constraints;
using Woodshed.Domain.Exceptions;
using Woodshed.Domain.Identity;

namespace Woodshed.Domain;

[Table("tb_post_comment")]
public class PostComment : BaseDomainModel
{
    private PostComment() { }

    [Column("id")]
    [Key]
    [MaxLength(EntityConstraints.IdLength)]
    public string Id { get; private set; } = Guid.NewGuid().ToString();

    [Column("content")]
    [MaxLength(PostCommentConstraints.ContentMaxLength)]
    public string Content { get; private set; } = string.Empty;

    [Column("has_been_edited")]
    public bool HasBeenEdited { get; private set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    [Column("edited_at")]
    public DateTime? EditedAt { get; private set; }

    [Column("user_id")]
    [MaxLength(EntityConstraints.IdLength)]
    public string UserId { get; private set; } = string.Empty;

    [Column("post_id")]
    [MaxLength(EntityConstraints.IdLength)]
    public string PostId { get; private set; } = string.Empty;

    public ApplicationUser User { get; private set; } = null!;
    public Post Post { get; private set; } = null!;

    internal static PostComment Create(string postId, string userId, string content) => new()
    {
        PostId = postId,
        UserId = userId,
        Content = content,
    };

    public void Edit(string content, string userId)
    {
        if (UserId != userId)
            throw new DomainForbiddenException("You cannot update others posts comments");

        Content = content;
        HasBeenEdited = true;
        EditedAt = DateTime.UtcNow;
    }

    public void PrepareDelete(string userId)
    {
        if (UserId != userId)
            throw new DomainForbiddenException("You cannot delete others posts comments");
    }
}
