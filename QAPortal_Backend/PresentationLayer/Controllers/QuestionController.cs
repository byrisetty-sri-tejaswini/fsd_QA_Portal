using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;

namespace QAPortal_Backend.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]

    public class QuestionController : ControllerBase
    {
        private readonly IQuestionService _questionService;
        private readonly IBaseService _baseService;
        private readonly IUserService _userService;

        public QuestionController(IQuestionService questionService, IBaseService baseService, IUserService userService)
        {
            _questionService = questionService;
            _baseService = baseService;
            _userService = userService;
        }

        [HttpGet("only")]
        [AllowAnonymous]
        public async Task<ActionResult<List<QuestionDTO>>> GetOnlyQuestions()
        {
            return Ok(await _questionService.GetOnlyAllQuestions());
        }

        [HttpGet]
        public async Task<ActionResult<List<QuestionDTO>>> GetQuestions()
        {
            return Ok(await _questionService.GetAllQuestions());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<QuestionDTO>> GetQuestion(int id)
        {
            var question = await _questionService.GetQuestion(id);
            if (question == null)
            {
                return NotFound();
            }
            return Ok(question);
        }

        [HttpPost]
        public async Task<ActionResult<QuestionDTO>> CreateQuestion(QuestionCreateDTO questionCreateDTO)
        {
            try
            {
                var userId = _baseService.GetUserId();
                var question = await _questionService.CreateQuestion(questionCreateDTO, userId);
                return CreatedAtAction(nameof(GetQuestion), new { id = question.Id }, question);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<QuestionDTO>> UpdateQuestion(int id, QuestionCreateDTO questionCreateDTO)
        {
            try
            {
                var userId = _baseService.GetUserId();
                var userRole = _baseService.GetUserRole();
                var question = await _questionService.UpdateQuestion(id, questionCreateDTO, userId, userRole);
                return Ok(question);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteQuestion(int id)
        {
            try
            {
                var userId = _baseService.GetUserId();
                var userRole = _baseService.GetUserRole();
                await _questionService.DeleteQuestion(id, userId, userRole);
                return NoContent();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost("{id}/end")]
        public async Task<ActionResult> EndConversation(int id)
        {
            try
            {
                var userId = _baseService.GetUserId();
                var userRole = _baseService.GetUserRole();

                var result = await _userService.EndConversationAsync(id, userId, userRole);
                
                if (result)
                {
                    return Ok(new { message = "Conversation ended successfully" });
                }
                
                return BadRequest("Failed to end conversation");
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}