using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Woodshed.Domain.Common;
using Woodshed.Domain.Constraints;
using Woodshed.Domain.Identity;

namespace Woodshed.Domain;

[Table("tb_photo")]
public class Photo : BaseDomainModel
{
    [Column("id")]
    [Key]
    [MaxLength(EntityConstraints.IdLength)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Column("url")]
    [MaxLength(PhotoConstraints.UrlMaxLength)]
    public required string Url { get; set; }

    [Column("public_id")]
    [MaxLength(PhotoConstraints.PublicIdMaxLength)]
    public string PublicId { get; set; } = string.Empty;

    [Column("user_id")]
    [MaxLength(EntityConstraints.IdLength)]
    public string UserId { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
}
