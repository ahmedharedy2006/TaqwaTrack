using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaqwaTrack.Infrastructure.Identity;

namespace TaqwaTrack.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(static user => user.FullName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(static user => user.CreatedOnUtc)
                .HasDefaultValueSql("GETUTCDATE()");
        });
    }
}
