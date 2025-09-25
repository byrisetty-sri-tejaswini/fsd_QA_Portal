
namespace QAPortal_Backend.Shared.DTOs;

public class ApprovalRequestDTO
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string ApprovalType { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovedAt { get; set; }

    public UserDTO User { get; set; }
}