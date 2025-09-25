using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.BusinessLogicLayer.Services;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;

namespace QAPortal_Backend.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AnswerController : ControllerBase
    {
        private readonly IAnswerService _answerService;
        private readonly IBaseService _baseService;

        public AnswerController(IAnswerService answerService, IBaseService baseService)
        {
            _answerService = answerService;
            _baseService = baseService;
        }

        [HttpGet("question/{questionId}")]
        [AllowAnonymous]
        public async Task<ActionResult<List<AnswerDTO>>> GetAnswersByQuestionId(int questionId)
        {
            return Ok(await _answerService.GetAnswersByQuestionIdAsync(questionId));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AnswerDTO>> GetAnswer(int id)
        {
            var answer = await _answerService.GetAnswerByIdAsync(id);
            if (answer == null)
            {
                return NotFound();
            }
            return Ok(answer);
        }

        [HttpPost("{questionId}")]
        public async Task<ActionResult<AnswerDTO>> CreateAnswer(AnswerCreateDTO answerCreateDTO, int questionId)
        {
            try
            {
                var userId = _baseService.GetUserId();
                var answer = await _answerService.CreateAnswerAsync(answerCreateDTO, userId, questionId);
                return CreatedAtAction(nameof(GetAnswer), new { id = answer.Id }, answer);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AnswerDTO>> UpdateAnswer(int id, AnswerCreateDTO answerCreateDTO)
        {
            try
            {
                var userId = _baseService.GetUserId();
                var userRole = _baseService.GetUserRole();  
                var answer = await _answerService.UpdateAnswerAsync(id, answerCreateDTO, userId, userRole);
                return Ok(answer);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAnswer(int id)
        {
            try
            {
                var userId = _baseService.GetUserId();
                var userRole = _baseService.GetUserRole();
                await _answerService.DeleteAnswerAsync(id, userId, userRole);
                return NoContent();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}