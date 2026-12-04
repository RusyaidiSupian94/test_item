using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

// DbContext ialah jambatan antara class C# dan table SQLite.
public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<EmailConfig> EmailConfigs => Set<EmailConfig>();
    public DbSet<Profile> Profiles => Set<Profile>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // One user mempunyai satu profile.
        // Profile.UserId ialah foreign key kepada Users.Id.
        modelBuilder.Entity<Profile>()
            .HasOne(profile => profile.User)
            .WithOne(user => user.Profile)
            .HasForeignKey<Profile>(profile => profile.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
