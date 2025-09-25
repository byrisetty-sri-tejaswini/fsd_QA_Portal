using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.Shared.Enums;

namespace QAPortal_Backend.DataAccessLayer.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> entity)
        {
            // Property configurations
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Role).HasConversion<string>();  
            entity.Property(u => u.Username).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(255); // Adjusted to match typical email length
            entity.Property(u => u.Password).IsRequired();
            entity.Property(u => u.IsApproved).HasDefaultValue(false);
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            // Relationships with cascading delete
            entity.HasMany(u => u.Questions)
                  .WithOne(q => q.User)
                  .HasForeignKey(q => q.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(u => u.Answers)
                  .WithOne(a => a.User)
                  .HasForeignKey(a => a.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(u => u.ApprovalRequests)
                  .WithOne(ar => ar.User)
                  .HasForeignKey(ar => ar.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Optional: Add index for better query performance
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();
        }
    }
}