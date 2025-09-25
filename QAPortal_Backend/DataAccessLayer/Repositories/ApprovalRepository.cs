using Microsoft.EntityFrameworkCore;  // For Include, Where on IQueryable
using QAPortal_Backend.DataAccessLayer.Data;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Interfaces;

namespace QAPortal_Backend.DataAccessLayer.Repositories
{
    public class ApprovalRepository : GenericRepository<ApprovalRequest>, IApprovalRepository
    {
        public ApprovalRepository(QAPortalDbContext context) : base(context)
        {
        }

        public IQueryable<ApprovalRequest> GetQueryableByUserIdAndStatus(int userId, string status)
        {
            return GetAll().Where(ar => ar.UserId == userId && ar.Status == status);
        }

        public IQueryable<ApprovalRequest> GetQueryableByUserIdAndApprovalType(int userId, string approvalType)
        {
            return GetAll().Where(ar => ar.UserId == userId && ar.ApprovalType == approvalType);
        }

        public IQueryable<ApprovalRequest> GetQueryablePendingRoleRequests()
        {
            return GetAll()
                .Where(ar => ar.Status == "Pending" && ar.ApprovalType == "Role")
                .Include(ar => ar.User);  
        }
    }
}
