using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AbokiFx_bdc.Controllers
{
    [ApiController]
    [Route("api/bdc-admin")]
    [Authorize(Policy = "PlatformAdminPolicy")]
    public class BdcAdminController : ControllerBase
    {
        private readonly IBdcCompanyService _bdcCompanyService;

        public BdcAdminController(IBdcCompanyService bdcCompanyService)
        {
            _bdcCompanyService = bdcCompanyService;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpGet("companies")]
        public async Task<IActionResult> GetCompanies([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? status = null)
        {
            var result = await _bdcCompanyService.GetAllBdcCompaniesAsync(page, pageSize, status);
            return StatusCode(result.Code, result);
        }

        [HttpGet("companies/{companyId}")]
        public async Task<IActionResult> GetCompanyById(string companyId)
        {
            var result = await _bdcCompanyService.GetBdcCompanyByIdAsync(companyId);
            return StatusCode(result.Code, result);
        }

        [HttpPost("companies/{companyId}/review")]
        public async Task<IActionResult> ReviewCompany(string companyId, [FromBody] BdcReviewDecisionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var adminUserId = GetUserId();
            if (string.IsNullOrEmpty(adminUserId))
                return Unauthorized();

            var result = await _bdcCompanyService.ReviewBdcApplicationAsync(companyId, adminUserId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpPost("companies/{companyId}/documents/{documentId}/review")]
        public async Task<IActionResult> ReviewDocument(string companyId, string documentId, [FromBody] DocumentReviewDecisionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var adminUserId = GetUserId();
            if (string.IsNullOrEmpty(adminUserId))
                return Unauthorized();

            var result = await _bdcCompanyService.ReviewBdcDocumentAsync(companyId, documentId, adminUserId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpPost("companies/{companyId}/start-review")]
        public async Task<IActionResult> StartReview(string companyId)
        {
            var adminUserId = GetUserId();
            if (string.IsNullOrEmpty(adminUserId)) return Unauthorized();

            var result = await _bdcCompanyService.StartReviewAsync(companyId, adminUserId);
            return StatusCode(result.Code, result);
        }

        [HttpPost("companies/{companyId}/request-additional-info")]
        public async Task<IActionResult> RequestAdditionalInfo(string companyId, [FromBody] RequestAdditionalInfoDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var adminUserId = GetUserId();
            if (string.IsNullOrEmpty(adminUserId)) return Unauthorized();

            var result = await _bdcCompanyService.RequestAdditionalInfoAsync(companyId, adminUserId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpPost("companies/{companyId}/activate")]
        public async Task<IActionResult> ActivateBdc(string companyId)
        {
            var adminUserId = GetUserId();
            if (string.IsNullOrEmpty(adminUserId)) return Unauthorized();

            var result = await _bdcCompanyService.ActivateBdcAsync(companyId, adminUserId);
            return StatusCode(result.Code, result);
        }

        [HttpPost("companies/{companyId}/suspend")]
        public async Task<IActionResult> SuspendBdc(string companyId, [FromBody] OperationalStatusActionDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var adminUserId = GetUserId();
            if (string.IsNullOrEmpty(adminUserId)) return Unauthorized();

            var result = await _bdcCompanyService.SuspendBdcAsync(companyId, adminUserId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpPost("companies/{companyId}/reactivate")]
        public async Task<IActionResult> ReactivateBdc(string companyId, [FromBody] OperationalStatusActionDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var adminUserId = GetUserId();
            if (string.IsNullOrEmpty(adminUserId)) return Unauthorized();

            var result = await _bdcCompanyService.ReactivateBdcAsync(companyId, adminUserId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpGet("companies/{companyId}/history")]
        public async Task<IActionResult> GetCompanyHistory(string companyId)
        {
            var result = await _bdcCompanyService.GetCompanyHistoryAsync(companyId);
            return StatusCode(result.Code, result);
        }

        [HttpGet("companies/{companyId}/branches")]
        public async Task<IActionResult> GetCompanyBranches(string companyId)
        {
            var result = await _bdcCompanyService.GetCompanyBranchesAsync(companyId);
            return StatusCode(result.Code, result);
        }

        [HttpGet("companies/{companyId}/directors")]
        public async Task<IActionResult> GetCompanyDirectors(string companyId)
        {
            var result = await _bdcCompanyService.GetCompanyDirectorsAsync(companyId);
            return StatusCode(result.Code, result);
        }
    }
}
