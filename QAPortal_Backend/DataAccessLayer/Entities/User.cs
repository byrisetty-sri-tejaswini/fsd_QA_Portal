
using QAPortal_Backend.Shared.Enums;
namespace QAPortal_Backend.DataAccessLayer.Entities
{

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; } = UserRole.Default;
        public bool IsApproved { get; set; } = false;
        public DateTime CreatedAt { get; set; }

        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<Answer> Answers { get; set; } = new List<Answer>();
        public ICollection<ApprovalRequest> ApprovalRequests { get; set; } = new List<ApprovalRequest>();

    }
}