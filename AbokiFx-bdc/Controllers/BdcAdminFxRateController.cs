using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AbokiFx_bdc.Controllers
{
    [ApiController]
    [Route("api/bdc-admin/rates")]
    [Authorize(Policy = "PlatformAdminPolicy")]
    public class BdcAdminFxRateController : ControllerBase
    {
        private readonly IFxRateService _fxRateService;

        public BdcAdminFxRateController(IFxRateService fxRateService)
        {
            _fxRateService = fxRateService;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpPost("benchmark")]
        public async Task<IActionResult> SetBenchmark([FromBody] SetBenchmarkRateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var adminUserId = GetUserId();
            if (string.IsNullOrEmpty(adminUserId)) return Unauthorized();

            var result = await _fxRateService.SetBenchmarkRateAsync(adminUserId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpGet("benchmark/history")]
        public async Task<IActionResult> GetBenchmarkHistory([FromQuery] string currencyPair = "USD/NGN")
        {
            var result = await _fxRateService.GetBenchmarkHistoryAsync(currencyPair);
            return StatusCode(result.Code, result);
        }

        [HttpGet("global")]
        public async Task<IActionResult> GetGlobalRates([FromQuery] string? bdcCompanyId = null, [FromQuery] RateComplianceStatus? complianceStatus = null)
        {
            var result = await _fxRateService.GetGlobalRatesAsync(bdcCompanyId, complianceStatus);
            return StatusCode(result.Code, result);
        }

        [HttpGet("violations")]
        public async Task<IActionResult> GetViolations()
        {
            var result = await _fxRateService.GetComplianceViolationsAsync();
            return StatusCode(result.Code, result);
        }

        [HttpGet("companies/{bdcCompanyId}/history")]
        public async Task<IActionResult> GetBdcHistory(string bdcCompanyId, [FromQuery] string currencyPair = "USD/NGN")
        {
            var result = await _fxRateService.GetBdcRateHistoryAsync(bdcCompanyId, currencyPair);
            return StatusCode(result.Code, result);
        }

        [HttpPost("{rateId}/intervene")]
        public async Task<IActionResult> Intervene(string rateId, [FromBody] AdminRateInterventionDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var adminUserId = GetUserId();
            if (string.IsNullOrEmpty(adminUserId)) return Unauthorized();

            var result = await _fxRateService.InterveneOnRateAsync(rateId, adminUserId, dto);
            return StatusCode(result.Code, result);
        }
    }
}
