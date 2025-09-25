using Microsoft.AspNetCore.Mvc;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;

namespace QAPortal_Backend.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserDTO>> Register(UserCreateDTO userCreateDTO)
        {
            try
            {
                var user = await _authService.Register(userCreateDTO, false);
                return CreatedAtAction(nameof(Register), user);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<ResponseDto>> Login(UserLoginDTO userLoginDTO)
        {
            try
            {
                var response = await _authService.Login(userLoginDTO.Username, userLoginDTO.Password);
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Unauthorized(ex.Message);
            }
        }
    }
}