using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.DataAccessLayer.Configurations
{
    public class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> entity)
        {
            // Property configurations
            entity.HasKey(q => q.Id);
            entity.Property(q => q.Title).IsRequired().HasMaxLength(200);
            entity.Property(q => q.Content).IsRequired();
            entity.Property(q => q.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(q => q.IsEnded).HasDefaultValue(false);

            // Relationships
            entity.HasOne(q => q.User)
                  .WithMany(u => u.Questions)
                  .HasForeignKey(q => q.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(q => q.Answers)
                  .WithOne(a => a.Question)
                  .HasForeignKey(a => a.QuestionId)
                  .OnDelete(DeleteBehavior.NoAction); // Cascade delete Answers when Question is deleted

            // Optional: Index on UserId for faster queries
            entity.HasIndex(q => q.UserId);
        }
    }
}