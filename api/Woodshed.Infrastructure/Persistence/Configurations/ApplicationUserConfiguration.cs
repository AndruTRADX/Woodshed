using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Woodshed.Domain.Constraints;
using Woodshed.Domain.Identity;

namespace Woodshed.Infrastructure.Persistence.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.Id).HasMaxLength(EntityConstraints.IdLength);

        builder.HasIndex(u => u.NickName).IsUnique();
    }
}
