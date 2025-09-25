using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Configurations;

namespace QAPortal_Backend.DataAccessLayer.Data;

public class QAPortalDbContext : DbContext
{
    public QAPortalDbContext(DbContextOptions<QAPortalDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Answer> Answers { get; set; }
    public DbSet<ApprovalRequest> ApprovalRequests { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new QuestionConfiguration());
        modelBuilder.ApplyConfiguration(new AnswerConfiguration());
        modelBuilder.ApplyConfiguration(new ApprovalRequestConfiguration());

        base.OnModelCreating(modelBuilder);

    }
    // private static string HashPassword(string password)
    // {
    //     using (var sha256 = System.Security.Cryptography.SHA256.Create())
    //     {
    //         var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
    //         return System.Convert.ToBase64String(hashedBytes);
    //     }
    // }
}

