using AbokiFx_bdc.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AbokiFx_bdc.Controllers
{
    [ApiController]
    [Route("api/bdc-admin/finance")]
    [Authorize(Policy = "PlatformAdminPolicy")]
    public class BdcAdminFinanceController : ControllerBase
    {
        private readonly IFinancialAccountService _financialAccountService;
        private readonly ILedgerService _ledgerService;

        public BdcAdminFinanceController(
            IFinancialAccountService financialAccountService,
            ILedgerService ledgerService)
        {
            _financialAccountService = financialAccountService;
            _ledgerService = ledgerService;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpGet("master-float")]
        public async Task<IActionResult> GetMasterFloat()
        {
            var result = await _financialAccountService.GetMasterUsdFloatAsync();
            return StatusCode(result.Code, result);
        }

        [HttpPost("master-float/fund")]
        public async Task<IActionResult> FundMasterFloat([FromBody] FundMasterFloatDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var adminUserId = GetUserId();
            if (string.IsNullOrEmpty(adminUserId)) return Unauthorized();

            var result = await _financialAccountService.FundMasterUsdFloatAsync(adminUserId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpGet("allocations")]
        public async Task<IActionResult> GetAllAllocations()
        {
            var result = await _financialAccountService.GetAllAllocationsAsync();
            return StatusCode(result.Code, result);
        }

        [HttpPost("allocations")]
        public async Task<IActionResult> AllocateUsdLiquidity([FromBody] AllocateUsdLiquidityDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var adminUserId = GetUserId();
            if (string.IsNullOrEmpty(adminUserId)) return Unauthorized();

            var result = await _financialAccountService.AllocateUsdLiquidityAsync(adminUserId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpGet("allocations/history")]
        public async Task<IActionResult> GetAllocationHistory([FromQuery] string? bdcCompanyId = null)
        {
            var result = await _financialAccountService.GetAllocationHistoryAsync(bdcCompanyId);
            return StatusCode(result.Code, result);
        }

        [HttpGet("ledger/journals")]
        public async Task<IActionResult> GetLedgerJournals([FromQuery] string? bdcCompanyId = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _ledgerService.GetJournalsAsync(bdcCompanyId, page, pageSize);
            return StatusCode(result.Code, result);
        }
    }
}
