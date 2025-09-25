using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;


namespace QAPortal_Backend.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAuthService _authService;

        private readonly IBaseService _baseService;

        public UserController(IUserService userService, IBaseService baseService, IAuthService authService)
        {
            _userService = userService;
            _baseService = baseService;
            _authService = authService;

        }

        [HttpGet("profile")]
        public async Task<ActionResult<UserDTO>> GetUserProfileAsync(int id)
        {
            var currentUserId = _baseService.GetUserId();
            var user = await _userService.GetUserProfileAsync(currentUserId);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPost("adduser")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddUser([FromBody] UserCreateDTO userCreateDto)
        {
            try
            {
                var newUser = await _authService.Register(userCreateDto,true);
                return Ok(newUser);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<UserDTO>>> GetUsers()
        {
            return Ok(await _userService.GetAllUsers());
        }
        /// <summary>
        /// /
        /// </summary>
        /// <returns></returns>
        [HttpGet("approval")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<UserDTO>>> GetUsersForApproval()
        {
            return Ok(await _userService.GetAllUsersForApproval());
        }
        [HttpPost("approve/{userId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<bool>> ApproveUser(int userId)
        {
            try
            {
                var result = await _userService.ApproveUser(userId);
                return NoContent();
            }
            catch (Exception e)
            {
                return BadRequest(new { error = e.Message });
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> GetUser(int id)
        {
            var user = await _userService.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserDTO>> UpdateUser(int id, [FromBody] UserUpdateDTO userUpdateDTO)
        {
            // System.Console.WriteLine("id");
            try
            {
                var updatedUser = await _userService.UpdateUser(id, userUpdateDTO);
                return Ok(updatedUser);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<UserDTO>> Create([FromBody] UserCreateDTO userCreateDTO)
        {
            try
            {
                var createdUser = await _authService.Register(userCreateDTO,false);
                return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, createdUser);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            try
            {
                var currentUserId = _baseService.GetUserId();
                var currentUserRole = _baseService.GetUserRole();
                await _userService.DeleteUser(id, currentUserId, currentUserRole);
                return NoContent();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }

        }
        [HttpPost("request-post-approval")]
        public async Task<IActionResult> RequestPostApproval()
        {
            try
            {
                var currentUserId = _baseService.GetUserId();
                await _userService.SendPostRequestAsync(currentUserId);
                return Ok(new { message = "Post approval request sent successfully. Await admin approval." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while sending the request." });
            }
        }
        
        [HttpGet("{userId}/questions")]
        public async Task<ActionResult<List<QuestionDTO>>> GetUserQuestions(int userId)
        {
            try
            {
                var questions = await _userService.GetUserQuestionsAsync(userId);
                return Ok(questions);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message); // 403 Forbidden
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        // NEW: Get user's answers
        [HttpGet("{userId}/answers")]
        public async Task<ActionResult<List<AnswerDTO>>> GetUserAnswers(int userId)
        {
            try
            {
                var answers = await _userService.GetUserAnswersAsync(userId);
                return Ok(answers);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
             catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}