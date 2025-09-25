using AutoMapper;
using Microsoft.EntityFrameworkCore;  // For AnyAsync, ToListAsync, FirstOrDefaultAsync on IQueryable
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.Shared.Enums;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{
    public class UserService : BaseService, IUserService

    {
        private readonly IUserRepository _userRepository;
        private readonly IGenericRepository<ApprovalRequest> _approvalRepository;
        private readonly IGenericRepository<Question> _questionRepository;
        private readonly IGenericRepository<Answer> _answerRepository;
        private readonly IBaseService _baseService;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor httpContextAccessor;

        public UserService(
            IUserRepository userRepository,
            IGenericRepository<ApprovalRequest> approvalRepository,
            IGenericRepository<Question> questionRepository,
            IGenericRepository<Answer> answerRepository,
            IBaseService baseService,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _userRepository = userRepository;
            _approvalRepository = approvalRepository;
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _baseService = baseService;
            _mapper = mapper;
        }

        public async Task<UserDTO> GetUserProfileAsync(int userId)
        {
            // Business authorization: Self or admin
            var currentUserId = _baseService.GetUserId();
            var currentUserRole = _baseService.GetUserRole();
            if (currentUserId != userId && currentUserRole != UserRole.Admin.ToString())
            {
                throw new UnauthorizedAccessException("You can only view your own profile or as an admin.");
            }

            // Business validation: User exists (inherited GetByIdAsync)
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User  with ID {userId} not found.");
            }

            return _mapper.Map<UserDTO>(user);
        }

        // Consolidated: Use for both self-reg and admin adds (autoApprove=true for admins)
        // public async Task<UserDTO> CreateUserAsync(UserCreateDTO userCreateDTO, bool autoApprove = false)
        // {
        //     // Business validations: Required fields
        //     if (string.IsNullOrEmpty(userCreateDTO.Username) || string.IsNullOrEmpty(userCreateDTO.Email) || string.IsNullOrEmpty(userCreateDTO.Password))
        //     {
        //         throw new ArgumentException("Username, Email, and Password are required.");
        //     }

        //     // Business rule: Check duplicates (use specific IQueryable for efficiency)
        //     var usernameExists = await _userRepository.GetQueryableByUsername(userCreateDTO.Username).AnyAsync();
        //     var emailExists = await _userRepository.GetQueryableByEmail(userCreateDTO.Email).AnyAsync();
        //     if (usernameExists || emailExists)
        //     {
        //         throw new InvalidOperationException("A user with this email or username already exists.");
        //     }

        //     // Map and apply business defaults
        //     var user = _mapper.Map<User>(userCreateDTO);
        //     user.Password = HashPassword(userCreateDTO.Password);
        //     user.IsApproved = autoApprove;  // false for self-reg, true for admin-added
        //     user.CreatedAt = DateTime.UtcNow;
        //     user.Role = UserRole.Default;  // Default role

        //     // Add (saves internally via inherited AddAsync)
        //     await _userRepository.AddAsync(user);

        //     return _mapper.Map<UserDTO>(user);
        // }

        public async Task<List<UserDTO>> GetAllUsers()
        {
            // Business rule: Get all users (admin view; optionally filter if needed)
            var users = await _userRepository.GetAll().ToListAsync();  // Inherited GetAll()
            return _mapper.Map<List<UserDTO>>(users);
        }

        public async Task<List<UserDTO>> GetAllUsersForApproval()
        {
            // Business logic: Compose IQueryable across repos for pending "PostingPermission" requests
            // Get pending UserIds from approvals (using generic GetAll())
            var pendingUserIds = await _approvalRepository
                .GetAll()  // IQueryable<ApprovalRequest>
                .Where(ar => ar.ApprovalType == "PostingPermission" && ar.Status == "Pending")
                .Select(ar => ar.UserId)
                .ToListAsync();

            if (!pendingUserIds.Any())
            {
                return new List<UserDTO>();
            }

            // Filter users: Pending request + not approved + not admin (using inherited GetAll())
            var users = await _userRepository
                .GetAll()  // IQueryable<User>
                .Where(u => pendingUserIds.Contains(u.Id) && !u.IsApproved && u.Role != UserRole.Admin)
                .ToListAsync();

            return _mapper.Map<List<UserDTO>>(users);
        }

        public async Task<bool> ApproveUser(int userId)
        {
            // Business validation: User exists (inherited GetByIdAsync)
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User  with ID {userId} not found.");
            }

            // Business rule: Check for pending approval request (compose using generic GetAll())
            var pendingRequest = await _approvalRepository
                .GetAll()  // IQueryable<ApprovalRequest>
                .FirstOrDefaultAsync(ar => ar.UserId == userId && ar.Status == "Pending" && ar.ApprovalType == "PostingPermission");

            if (pendingRequest == null)
            {
                throw new InvalidOperationException("No pending approval request found.");
            }

            // Business orchestration: Update both entities (saves internally; two separate saves)
            user.IsApproved = true;
            await _userRepository.UpdateAsync(user);  // Inherited, async void - fire-and-forget

            pendingRequest.Status = "Approved";
            pendingRequest.ApprovedAt = DateTime.UtcNow;
            await _approvalRepository.UpdateAsync(pendingRequest);  // Generic, async void - fire-and-forget

            return true;
        }

        public async Task<UserDTO> GetUserById(int id)
        {
            // Business validation: User exists (inherited GetByIdAsync)
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new KeyNotFoundException($"User  with ID {id} not found.");
            }

            return _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO> UpdateUser(int id, UserUpdateDTO userUpdateDTO)
        {
            // Business validation: User exists (inherited GetByIdAsync)

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new InvalidOperationException("User  not found.");
            }

            var currentUserId = GetUserId();
            var currentUserRole = GetUserRole();
            // Business rules: Update only changed fields, check duplicates excluding self (use specific IQueryable + additional filter)
            if (!string.IsNullOrEmpty(userUpdateDTO.Username) && userUpdateDTO.Username != user.Username)
            {
                var usernameExists = await _userRepository
                    .GetQueryableByUsername(userUpdateDTO.Username)
                    .AnyAsync(u => u.Id != id);  // Exclude current user
                if (usernameExists)
                {
                    throw new InvalidOperationException("Username already exists.");
                }
                user.Username = userUpdateDTO.Username;
            }

            if (!string.IsNullOrEmpty(userUpdateDTO.Email) && userUpdateDTO.Email != user.Email)
            {
                var emailExists = await _userRepository
                    .GetQueryableByEmail(userUpdateDTO.Email)
                    .AnyAsync(u => u.Id != id);
                if (emailExists)
                {
                    throw new InvalidOperationException("Email already exists.");
                }
                user.Email = userUpdateDTO.Email;
            }

            if (!string.IsNullOrEmpty(userUpdateDTO.Role))
            {
                var newRole = Enum.Parse<UserRole>(userUpdateDTO.Role);

                // Additional validation for role changes
                if (user.Role == UserRole.Admin && newRole != UserRole.Admin)
                {
                    // Check if this is the last admin
                    var adminCount = await _userRepository.GetAll()
                        .Where(u => u.Role == UserRole.Admin && u.Id != id)
                        .CountAsync();

                    if (adminCount == 0)
                    {
                        throw new InvalidOperationException("Cannot remove the last admin user.");
                    }
                }

                user.Role = newRole;
            }

            if (userUpdateDTO.IsApproved.HasValue)
            {
                user.IsApproved = userUpdateDTO.IsApproved.Value;
            }
            // Update (saves internally via inherited UpdateAsync)
            await _userRepository.UpdateAsync(user);

            return _mapper.Map<UserDTO>(user);
        }

        public async Task DeleteUser(int id, int currentUserId, string currentUserRole)
        {
            // Business validation: User exists (inherited GetByIdAsync)
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                throw new InvalidOperationException("User  not found.");
            }

            // Business authorization: Only admins
            if (currentUserRole != UserRole.Admin.ToString())
            {
                throw new UnauthorizedAccessException("Only admins can delete users.");
            }

            // Delete (saves internally via inherited DeleteAsync)
            await _userRepository.DeleteAsync(user);
            // await _userRepository.SaveAsync();
        }

        public async Task<bool> EndConversationAsync(int questionId, int userId, string userRole)
        {
            // Business authorization: Admin or question owner
            if (userRole != UserRole.Admin.ToString())
            {
                var question = await _questionRepository.GetByIdAsync(questionId);
                if (question == null || question.UserId != userId)
                {
                    throw new UnauthorizedAccessException("Only admins or question owners can end conversations.");
                }
            }

            // Business logic: Fetch and mark as ended (assume Question has IsEnded bool; adjust if Status string)
            var questionToEnd = await _questionRepository.GetByIdAsync(questionId);
            if (questionToEnd == null)
            {
                throw new KeyNotFoundException($"Question with ID {questionId} not found.");
            }

            questionToEnd.IsEnded = true;  // Or: questionToEnd.Status = "Closed";
            await _questionRepository.UpdateAsync(questionToEnd);  // Generic, async void - fire-and-forget, saves internally

            return true;
        }

        public async Task SendPostRequestAsync(int userId)
        {
            // Business validation: User exists
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new InvalidOperationException("User doesn't exist.");
            }

            // Business rule: Check for existing pending request (compose using generic GetAll())
            var existingPending = await _approvalRepository
                .GetAll()
                .AnyAsync(ar => ar.UserId == userId && ar.Status == "Pending" && ar.ApprovalType == "PostingPermission");

            if (existingPending)
            {
                throw new InvalidOperationException("Post approval request already pending.");
            }

            // Create and add (saves internally via generic AddAsync)
            var request = new ApprovalRequest
            {
                UserId = userId,
                ApprovalType = "PostingPermission",
                Status = "Pending",
                RequestedAt = DateTime.UtcNow
            };

            await _approvalRepository.AddAsync(request);
        }

        public async Task<List<QuestionDTO>> GetUserQuestionsAsync(int userId)
        {
            // Business authorization: Self or admin
            var currentUserId = _baseService.GetUserId();
            var currentUserRole = _baseService.GetUserRole();
            if (currentUserId != userId && currentUserRole != UserRole.Admin.ToString())
            {
                throw new UnauthorizedAccessException("You can only view your own questions or as an admin.");
            }

            // Business rule: Compose user's questions (using generic GetAll())
            var questions = await _questionRepository
                .GetAll()
                .Where(q => q.UserId == userId)
                .ToListAsync();  // Eager load if needed: .Include(q => q.Answers)

            return _mapper.Map<List<QuestionDTO>>(questions);
        }

        public async Task<List<AnswerDTO>> GetUserAnswersAsync(int userId)
        {
            // Business authorization: Self or admin
            var currentUserId = _baseService.GetUserId();
            var currentUserRole = _baseService.GetUserRole();
            if (currentUserId != userId && currentUserRole != UserRole.Admin.ToString())
            {
                throw new UnauthorizedAccessException("You can only view your own answers or as an admin.");
            }

            // Business rule: Compose user's answers (using generic GetAll())
            var answers = await _answerRepository
                .GetAll()
                .Where(a => a.UserId == userId)
                .ToListAsync();  // Eager load if needed: .Include(a => a.Question)

            return _mapper.Map<List<AnswerDTO>>(answers);
        }

        // Private utility for password hashing (business-agnostic)
        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
