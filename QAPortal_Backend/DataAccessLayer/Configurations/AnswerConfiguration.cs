using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.DataAccessLayer.Configurations
{
    public class AnswerConfiguration : IEntityTypeConfiguration<Answer>
    {
        public void Configure(EntityTypeBuilder<Answer> entity)
        {
            // Property configurations
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Content).IsRequired();
            entity.Property(a => a.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            // Relationships (cascading handled by Question and User configurations)
            // entity.HasOne(a => a.Question)
            //       .WithMany(q => q.Answers)
            //       .HasForeignKey(a => a.QuestionId)
            //       .OnDelete(DeleteBehavior.Cascade); // Already covered by QuestionConfiguration

            // entity.HasOne(a => a.User)
            //       .WithMany(u => u.Answers)
            //       .HasForeignKey(a => a.UserId)
            //       .OnDelete(DeleteBehavior.Cascade); // Already covered by UserConfiguration

            // Optional: Index on QuestionId and UserId
            entity.HasIndex(a => a.QuestionId);
            entity.HasIndex(a => a.UserId);
        }
    }
}