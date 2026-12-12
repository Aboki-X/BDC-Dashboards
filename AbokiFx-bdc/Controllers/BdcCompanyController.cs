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

        [HttpPut("draft")]
        [Authorize(Roles = RoleConstants.BdcAdmin)]
        public async Task<IActionResult> UpdateDraft([FromBody] UpdateBdcDraftDto dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _bdcCompanyService.UpdateDraftAsync(userId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpPost("submit")]
        [Authorize(Roles = RoleConstants.BdcAdmin)]
        public async Task<IActionResult> SubmitApplication()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _bdcCompanyService.SubmitApplicationAsync(userId);
            return StatusCode(result.Code, result);
        }

        [HttpPost("respond-additional-info")]
        [Authorize(Roles = RoleConstants.BdcAdmin)]
        public async Task<IActionResult> RespondToAdditionalInfo([FromBody] RespondAdditionalInfoDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _bdcCompanyService.RespondToAdditionalInfoAsync(userId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _bdcCompanyService.GetOwnHistoryAsync(userId);
            return StatusCode(result.Code, result);
        }

        [HttpPost("branches")]
        [Authorize(Roles = RoleConstants.BdcAdmin)]
        public async Task<IActionResult> AddBranch([FromBody] CreateBdcBranchDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _bdcCompanyService.AddBranchAsync(userId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _bdcCompanyService.GetOwnBranchesAsync(userId);
            return StatusCode(result.Code, result);
        }

        [HttpPost("directors")]
        [Authorize(Roles = RoleConstants.BdcAdmin)]
        public async Task<IActionResult> AddDirector([FromBody] CreateBdcDirectorDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _bdcCompanyService.AddDirectorAsync(userId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpGet("directors")]
        public async Task<IActionResult> GetDirectors()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _bdcCompanyService.GetOwnDirectorsAsync(userId);
            return StatusCode(result.Code, result);
        }
    }
}
