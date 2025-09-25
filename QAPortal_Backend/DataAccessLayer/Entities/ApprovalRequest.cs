using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.DataAccessLayer.Entities;

public class ApprovalRequest
{
    public int Id { get; set; }
    public int? UserId { get; set; }

    public string ApprovalType { get; set; } = "PostingPermission";
    public string Status { get; set; } = "Pending"; // Possible values: "Pending", "Approved", "Rejected"
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovedAt { get; set; }

    public User User { get; set; }
}