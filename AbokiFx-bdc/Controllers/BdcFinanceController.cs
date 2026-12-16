using AbokiFx_bdc.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AbokiFx_bdc.Controllers
{
    [ApiController]
    [Route("api/bdc-finance")]
    [Authorize(Policy = "BdcUserPolicy")]
    public class BdcFinanceController : ControllerBase
    {
        private readonly IFinancialAccountService _financialAccountService;

        public BdcFinanceController(IFinancialAccountService financialAccountService)
        {
            _financialAccountService = financialAccountService;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpPost("ngn-account/provision")]
        [Authorize(Policy = "BdcAdminPolicy")]
        public async Task<IActionResult> ProvisionNgnAccount()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _financialAccountService.ProvisionOrGetNgnCollectionAccountAsync(userId);
            return StatusCode(result.Code, result);
        }

        [HttpGet("ngn-account")]
        public async Task<IActionResult> GetNgnAccount()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _financialAccountService.GetOwnNgnCollectionAccountAsync(userId);
            return StatusCode(result.Code, result);
        }

        [HttpGet("usd-allocation")]
        public async Task<IActionResult> GetUsdAllocation()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _financialAccountService.GetOwnUsdAllocationAsync(userId);
            return StatusCode(result.Code, result);
        }

        [HttpGet("balances")]
        public async Task<IActionResult> GetBalances()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _financialAccountService.GetOwnBalancesAsync(userId);
            return StatusCode(result.Code, result);
        }

        [HttpGet("activity")]
        public async Task<IActionResult> GetActivity([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _financialAccountService.GetOwnFinancialActivityAsync(userId, page, pageSize);
            return StatusCode(result.Code, result);
        }
    }
}
