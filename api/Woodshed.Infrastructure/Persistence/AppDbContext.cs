using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Woodshed.Domain;
using Woodshed.Domain.Constraints;
using Woodshed.Domain.Identity;

namespace Woodshed.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Instrument> Instruments { get; set; }
    public DbSet<InstrumentProficiency> InstrumentProficiencies { get; set; }
    public DbSet<Photo> Photos { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<PostComment> PostComments { get; set; }
    public DbSet<PostLike> PostLikes { get; set; }
    public DbSet<UserFollower> UserFollowers { get; set; }
    public DbSet<UserInstrument> UserInstruments { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        #region Identity
        builder.Entity<IdentityUserClaim<string>>()
            .Property(c => c.UserId)
            .HasMaxLength(EntityConstraints.IdLength);

        builder.Entity<IdentityUserLogin<string>>()
            .Property(l => l.UserId)
            .HasMaxLength(EntityConstraints.IdLength);

        builder.Entity<IdentityUserToken<string>>()
            .Property(t => t.UserId)
            .HasMaxLength(EntityConstraints.IdLength);

        builder.Entity<IdentityUserRole<string>>()
            .Property(r => r.UserId)
            .HasMaxLength(EntityConstraints.IdLength);
        #endregion Identity

        var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
            v => v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
        );

        var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
            v => v.HasValue ? v.Value.ToUniversalTime() : v,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v
        );

        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime))
                {
                    property.SetValueConverter(dateTimeConverter);
                }
                else if (property.ClrType == typeof(DateTime?))
                {
                    property.SetValueConverter(nullableDateTimeConverter);
                }
            }
        }
    }
}
