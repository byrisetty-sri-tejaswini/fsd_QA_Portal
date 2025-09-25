using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;

namespace QAPortal_Backend.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ApprovalController : ControllerBase
    {
        private readonly IApprovalService _approvalService;
        private readonly IBaseService _baseService;

        public ApprovalController(IApprovalService approvalService, IAuthService authService, IBaseService baseService)
        {
            _approvalService = approvalService;
            _baseService = baseService;
        }

        [HttpPost("request-admin")]
        public async Task<IActionResult> RequestAdminApproval()
        {
            try
            {
                var userId = _baseService.GetUserId();
                var userDto = await _approvalService.RequestAdminApproval(userId);
                return Ok(userDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("approve-admin/{approvalId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveAdminRequest([FromRoute] int approvalId)
        {
            Console.WriteLine($"Route Data: {ControllerContext.RouteData.Values["approvalId"]}");
            // Console.WriteLine($"approvalId: {approvalId}");
            try
            {
                var approvedByUserId = _baseService.GetUserId();
                var userDto = await _approvalService.ApproveAdminRequest(approvalId, approvedByUserId);
                return Ok(userDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("pending-role-requests")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingRoleRequests()
        {
            try
            {
                var requests = await _approvalService.GetPendingRoleRequests();
                return Ok(requests);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}