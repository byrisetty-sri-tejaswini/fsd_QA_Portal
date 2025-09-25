using AutoMapper;
using Microsoft.EntityFrameworkCore;  // For AnyAsync, FirstOrDefaultAsync, ToListAsync on IQueryable
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.Shared.Enums;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{
    public class ApprovalService : IApprovalService
    {
        private readonly IApprovalRepository _approvalRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public ApprovalService(
            IApprovalRepository approvalRepository,
            IUserRepository userRepository,
            IMapper mapper)
        {
            _approvalRepository = approvalRepository ?? throw new ArgumentNullException(nameof(approvalRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<UserDTO> RequestAdminApproval(int userId)
        {
            // Business validation: User exists (via IUserRepository)
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User  with ID {userId} not found.");
            }

            // Business rule: Check for existing pending "Role" request (compose using specific IQueryable)
            var hasPendingRequest = await _approvalRepository
                .GetQueryableByUserIdAndApprovalType(userId, "Role")
                .AnyAsync(ar => ar.Status == "Pending");

            if (hasPendingRequest)
            {
                throw new InvalidOperationException("Admin approval request already pending.");
            }

            // Business rule: Check if any admins exist (using IUserRepository specific)
            var anyAdmins = await _userRepository.GetQueryableByRole(UserRole.Admin).AnyAsync();

            var approvalRequest = new ApprovalRequest
            {
                UserId = userId,
                ApprovalType = "Role",
                Status = "Pending",
                RequestedAt = DateTime.UtcNow  // Business default
            };

            if (!anyAdmins)
            {
                // Business orchestration: Auto-approve if no admins (update request + user)
                approvalRequest.Status = "Approved";
                approvalRequest.ApprovedAt = DateTime.UtcNow;
                user.Role = UserRole.Admin;
                user.IsApproved = true;
                await _userRepository.UpdateAsync(user);  // Inherited, async void - fire-and-forget, saves internally
            }

            // Add request (saves internally via inherited AddAsync)
            await _approvalRepository.AddAsync(approvalRequest);

            return _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO> ApproveAdminRequest(int approvalId, int approvedByUserId)
        {
            // Business validation: Approval request exists and is pending (fetch by ID first)
             Console.WriteLine($"approvalId: {approvalId}");
            var approvalRequest = await _approvalRepository.GetByIdAsync(approvalId);


            if (approvalRequest == null || approvalRequest.Status != "Pending")
            {
                    Console.WriteLine($"approvalRequest: {approvalRequest?.Id}");
                throw new InvalidOperationException("No pending admin approval request found.");
            }

            // Business validation: User exists (via IUserRepository)
            if (!approvalRequest.UserId.HasValue)
            {
                throw new InvalidOperationException("Approval request does not have a valid UserId.");
            }
            var user = await _userRepository.GetByIdAsync(approvalRequest.UserId.Value);
            if (user == null)
            {
                throw new KeyNotFoundException($"User  with ID {approvalRequest.UserId} not found.");
            }

            // Business rule: Optional - Check if approver is admin (inject IAuthService or use _userRepository.GetByIdAsync(approvedByUser Id).Role == UserRole.Admin)

            // Business orchestration: Approve request and update user role
            approvalRequest.Status = "Approved";
            approvalRequest.ApprovedAt = DateTime.UtcNow;
            user.Role = UserRole.Admin;
            
            await _userRepository.UpdateAsync(user); 
            await _approvalRepository.UpdateAsync(approvalRequest);  
    
            return _mapper.Map<UserDTO>(user);
        }

        public async Task<List<ApprovalRequestDTO>> GetPendingRoleRequests()
        {
            // Business rule: Get all pending "Role" requests with User include (using specific IQueryable)
            var requests = await _approvalRepository
                .GetQueryablePendingRoleRequests()  // Specific with filter + Include(User)
                .ToListAsync();

            return _mapper.Map<List<ApprovalRequestDTO>>(requests);
        }
    }
}
