using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AbokiFx_bdc.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = $"{RoleConstants.BdcAdmin},{RoleConstants.BdcStaff}")]
    public class BdcCompanyController : ControllerBase
    {
        private readonly IBdcCompanyService _bdcCompanyService;

        public BdcCompanyController(IBdcCompanyService bdcCompanyService)
        {
            _bdcCompanyService = bdcCompanyService;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        /// <summary>
        /// Dashboard — returns the BDC company registration status and
        /// whether the user is prompted to complete full registration (TIN + CAC docs).
        /// </summary>
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStatus()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _bdcCompanyService.GetDashboardStatusAsync(userId);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Complete full registration — submit TIN and CAC document details.
        /// This satisfies the dashboard prompt to finish onboarding.
        /// </summary>
        [HttpPost("complete-registration")]
        [Authorize(Roles = RoleConstants.BdcAdmin)]
        public async Task<IActionResult> CompleteRegistration([FromBody] CompleteFullRegistrationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _bdcCompanyService.CompleteFullRegistrationAsync(userId, dto);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Upload an individual compliance document (CAC, TIN, CBN licence, etc.).
        /// </summary>
        [HttpPost("documents/upload")]
        [Authorize(Roles = RoleConstants.BdcAdmin)]
        public async Task<IActionResult> UploadDocument([FromBody] UploadBdcDocumentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _bdcCompanyService.UploadDocumentAsync(userId, dto);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// List all compliance documents uploaded by the authenticated BDC company.
        /// </summary>
        [HttpGet("documents")]
        public async Task<IActionResult> GetDocuments()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _bdcCompanyService.GetCompanyDocumentsAsync(userId);
            return StatusCode(result.Code, result);
        }
    }
}
