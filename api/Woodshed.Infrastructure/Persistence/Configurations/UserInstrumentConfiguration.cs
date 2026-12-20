using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Woodshed.Domain;

namespace Woodshed.Infrastructure.Persistence.Configurations;

public class UserInstrumentConfiguration : IEntityTypeConfiguration<UserInstrument>
{
    public void Configure(EntityTypeBuilder<UserInstrument> builder)
    {
        builder.HasKey(ui => new { ui.InstrumentId, ui.UserId });

        builder.HasOne(ui => ui.User)
            .WithMany(u => u.UserInstruments)
            .HasForeignKey(ui => ui.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ui => ui.Instrument)
            .WithMany(i => i.UserInstruments)
            .HasForeignKey(ui => ui.InstrumentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ui => ui.Proficiency)
            .WithMany()
            .HasForeignKey(ui => ui.ProficiencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
