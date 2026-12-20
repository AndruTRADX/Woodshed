using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Woodshed.Domain.Common;
using Woodshed.Domain.Constraints;
using Woodshed.Domain.Identity;

namespace Woodshed.Domain;

[Table("tb_photo")]
public class Photo : BaseDomainModel
{
    private Photo() { }

    [Column("id")]
    [Key]
    [MaxLength(EntityConstraints.IdLength)]
    public string Id { get; private set; } = Guid.NewGuid().ToString();

    [Column("url")]
    [MaxLength(PhotoConstraints.UrlMaxLength)]
    public string Url { get; private set; } = string.Empty;

    [Column("public_id")]
    [MaxLength(PhotoConstraints.PublicIdMaxLength)]
    public string PublicId { get; private set; } = string.Empty;

    [Column("user_id")]
    [MaxLength(EntityConstraints.IdLength)]
    public string UserId { get; private set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public ApplicationUser User { get; private set; } = null!;

    internal static Photo Create(string userId, string url, string publicId) => new()
    {
        UserId = userId,
        Url = url,
        PublicId = publicId,
    };
}
