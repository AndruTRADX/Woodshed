using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Woodshed.Domain.Common;
using Woodshed.Domain.Constraints;

namespace Woodshed.Domain;

[Table("tb_instrument")]
public class Instrument : BaseDomainModel
{
    [Column("id")]
    [Key]
    [MaxLength(EntityConstraints.IdLength)]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Column("name")]
    [MaxLength(InstrumentConstraints.NameMaxLength)]
    public required string  Name { get; set; }

    public List<UserInstrument> UserInstruments { get; set; }  = [];
}
