using JwtAuth.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace JwtAuth.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.HasKey(u => u.Id);
            user.Property(u => u.Email).IsRequired().HasMaxLength(256);
            user.HasIndex(u => u.Email).IsUnique();
            user.Property(u => u.PasswordHash).IsRequired();
            user.Property(u => u.Role).IsRequired().HasMaxLength(32);
        });

        modelBuilder.Entity<RefreshToken>(token =>
        {
            token.HasKey(t => t.Id);

            // One User -> many RefreshTokens. Deleting a user deletes their tokens.
            token.HasOne(t => t.User)
                 .WithMany(u => u.RefreshTokens)
                 .HasForeignKey(t => t.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

            // SHA-256 hex = 64 chars. Unique: every lookup during refresh is "WHERE TokenHash = @hash".
            token.Property(t => t.TokenHash).IsRequired().HasMaxLength(64);
            token.HasIndex(t => t.TokenHash).IsUnique();

            token.Property(t => t.ReplacedByTokenHash).HasMaxLength(64);
            token.Property(t => t.RevokedReason).HasMaxLength(32);

            // Used for "list/revoke this user's sessions" and "revoke this whole family".
            token.HasIndex(t => t.UserId);
            token.HasIndex(t => t.FamilyId);
        });

        // SQLite has no real datetime type; EF stores TEXT and reads values back with Kind=Unspecified.
        // Mark every DateTime as UTC on read so comparisons and JSON output stay correct.
        var utcConverter = new ValueConverter<DateTime, DateTime>(
            v => v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                {
                    property.SetValueConverter(utcConverter);
                }
            }
        }
    }
}
