using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Repositories;

namespace QAPortal_Backend.DataAccessLayer.Interfaces
{
    public interface IApprovalRepository : IGenericRepository<ApprovalRequest>
    {
       IQueryable<ApprovalRequest> GetQueryableByUserIdAndStatus(int userId, string status);
        IQueryable<ApprovalRequest> GetQueryableByUserIdAndApprovalType(int userId, string approvalType);
        IQueryable<ApprovalRequest> GetQueryablePendingRoleRequests(); 
    }
}