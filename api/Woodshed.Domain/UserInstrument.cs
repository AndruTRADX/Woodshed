using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Woodshed.Domain.Common;
using Woodshed.Domain.Constraints;
using Woodshed.Domain.Enums;
using Woodshed.Domain.Identity;

namespace Woodshed.Domain;

[Table("tb_user_instrument")]
public class UserInstrument : BaseDomainModel
{
    private UserInstrument() { }

    [Column("user_id")]
    [MaxLength(EntityConstraints.IdLength)]
    public string UserId { get; private set; } = string.Empty;

    [Column("instrument_id")]
    [MaxLength(EntityConstraints.IdLength)]
    public string InstrumentId { get; private set; } = string.Empty;

    [Column("started_playing_at")]
    public DateOnly StartedPlayingAt { get; private set; }

    [Column("proficiency_id", TypeName = "varchar(20)")]
    public ProficiencyLevel ProficiencyId { get; private set; }

    public ApplicationUser User { get; private set; } = null!;
    public Instrument Instrument { get; private set; } = null!;
    public InstrumentProficiency Proficiency { get; private set; } = null!;

    public static UserInstrument Create(string userId, string instrumentId, ProficiencyLevel proficiencyId, DateOnly startedPlayingAt) => new()
    {
        UserId = userId,
        InstrumentId = instrumentId,
        ProficiencyId = proficiencyId,
        StartedPlayingAt = startedPlayingAt,
    };

    public void Update(ProficiencyLevel proficiencyId, DateOnly startedPlayingAt)
    {
        ProficiencyId = proficiencyId;
        StartedPlayingAt = startedPlayingAt;
    }
}
