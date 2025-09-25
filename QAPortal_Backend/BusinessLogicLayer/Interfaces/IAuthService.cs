using QAPortal_Backend.Shared.DTOs;

namespace QAPortal_Backend.BusinessLogicLayer.Interfaces
{
    public interface IAuthService 
    {
        Task<UserDTO> Register(UserCreateDTO userCreateDTO, bool autoApprove);
        Task<ResponseDto> Login(string username, string password);
        Task<bool> UserExists(string username);
        
    }
}