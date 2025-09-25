using Microsoft.AspNetCore.Http;
using System.Security.Claims;

using QAPortal_Backend.BusinessLogicLayer.Interfaces;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{
    public class BaseService : IBaseService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public BaseService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public int GetUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                throw new Exception("User ID claim is missing or invalid.");
            }
            return userId;
        }

        public string GetUserRole()
        {
            var roleClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Role);
            if (roleClaim == null)
            {
                throw new Exception("Role claim is missing.");
            }
            return roleClaim.Value;
        }
    }
}