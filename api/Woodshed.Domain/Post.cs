using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Woodshed.Domain.Common;
using Woodshed.Domain.Constraints;
using Woodshed.Domain.Identity;

namespace Woodshed.Domain;

[Table("tb_post")]
public class Post : BaseDomainModel
{
    [Column("id")]
    [Key]
    [MaxLength(EntityConstraints.IdLength)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Column("content")]
    [MaxLength(PostConstraints.ContentMaxLength)]
    public required string Content { get; set; }

    [Column("has_been_edited")]
    public bool HasBeenEdited { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("edited_at")]
    public DateTime? EditedAt { get; set; }

    [Column("user_id")]
    [MaxLength(EntityConstraints.IdLength)]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public List<PostLike> Likes { get; set; } = [];
    public List<PostComment> Comments { get; set; } = [];

    public void PrepareUpdate(string userId)
    {
        if (UserId != userId)
            throw new DomainException("You cannot update others posts");

        HasBeenEdited = true;
        EditedAt = DateTime.UtcNow;
    }

    public void PrepareDelete(string userId)
    {
        if (UserId != userId)
            throw new DomainException("You cannot delete others posts");
    }

    public void AddComment(PostComment comment, string userId)
    {
        comment.PostId = Id;
        comment.UserId = userId;

        Comments.Add(comment);
    }

    public void AddLike(string userId)
    {
        var like = new PostLike
        {
            PostId = Id,
            UserId = userId
        };

        Likes.Add(like);
    }
}
