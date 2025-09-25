using QAPortal_Backend.Shared.DTOs;

namespace QAPortal_Backend.BusinessLogicLayer.Interfaces
{
    public interface IApprovalService
    {
        Task<UserDTO> RequestAdminApproval(int userId);
        Task<UserDTO> ApproveAdminRequest(int approvalId, int approvedByUserId);
        Task<List<ApprovalRequestDTO>> GetPendingRoleRequests();
    }
}