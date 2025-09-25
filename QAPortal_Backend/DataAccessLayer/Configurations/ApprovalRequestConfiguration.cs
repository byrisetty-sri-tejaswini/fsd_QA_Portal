using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.DataAccessLayer.Configurations
{
    public class ApprovalRequestConfiguration : IEntityTypeConfiguration<ApprovalRequest>
    {
        public void Configure(EntityTypeBuilder<ApprovalRequest> entity)
        {
            // Property configurations
            entity.HasKey(ar => ar.Id);
            entity.Property(ar => ar.ApprovalType).IsRequired().HasMaxLength(50);
            entity.Property(ar => ar.Status).IsRequired().HasMaxLength(50);
            entity.Property(ar => ar.RequestedAt).HasDefaultValueSql("GETUTCDATE()");

            // // Relationship to User with cascading delete
            // entity.HasOne(ar => ar.User)
            //       .WithMany(u => u.ApprovalRequests)
            //       .HasForeignKey(ar => ar.UserId)
            //       .OnDelete(DeleteBehavior.Cascade);

            // Optional: Index on UserId and Status
            entity.HasIndex(ar => ar.UserId);
            entity.HasIndex(ar => ar.Status);
        }
    }
}