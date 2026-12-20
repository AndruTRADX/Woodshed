using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Woodshed.Domain.Common;
using Woodshed.Domain.Constraints;
using Woodshed.Domain.Exceptions;
using Woodshed.Domain.Identity;

namespace Woodshed.Domain;

[Table("tb_post")]
public class Post : BaseDomainModel
{
    private Post() { }

    [Column("id")]
    [Key]
    [MaxLength(EntityConstraints.IdLength)]
    public string Id { get; private set; } = Guid.NewGuid().ToString();

    [Column("content")]
    [MaxLength(PostConstraints.ContentMaxLength)]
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

    public ApplicationUser User { get; private set; } = null!;

    public List<PostLike> Likes { get; private set; } = [];
    public List<PostComment> Comments { get; private set; } = [];

    public static Post Create(string userId, string content) => new()
    {
        UserId = userId,
        Content = content,
    };

    public void Edit(string content, string userId)
    {
        if (UserId != userId)
            throw new DomainForbiddenException("You cannot update others posts");

        Content = content;
        HasBeenEdited = true;
        EditedAt = DateTime.UtcNow;
    }

    public void PrepareDelete(string userId)
    {
        if (UserId != userId)
            throw new DomainForbiddenException("You cannot delete others posts");
    }

    public PostComment AddComment(string userId, string content)
    {
        var comment = PostComment.Create(Id, userId, content);

        Comments.Add(comment);

        return comment;
    }

    public void AddLike(string userId)
    {
        Likes.Add(PostLike.Create(Id, userId));
    }
}
