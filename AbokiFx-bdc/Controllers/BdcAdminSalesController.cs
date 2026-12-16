using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AbokiFx_bdc.Controllers
{
    [ApiController]
    [Route("api/bdc-admin/sales")]
    [Authorize(Policy = "PlatformAdminPolicy")]
    public class BdcAdminSalesController : ControllerBase
    {
        private readonly ISalesAndPickupService _salesService;

        public BdcAdminSalesController(ISalesAndPickupService salesService)
        {
            _salesService = salesService;
        }

        [HttpGet("transactions")]
        public async Task<IActionResult> GetGlobalTransactions([FromQuery] string? bdcCompanyId, [FromQuery] TransactionQueryFilter filter)
        {
            var result = await _salesService.GetGlobalTransactionsAsync(bdcCompanyId, filter);
            return StatusCode(result.Code, result);
        }

        [HttpGet("pickups")]
        public async Task<IActionResult> GetGlobalPickups([FromQuery] string? bdcCompanyId = null, [FromQuery] CashPickupStatus? status = null)
        {
            var result = await _salesService.GetGlobalPickupsAsync(bdcCompanyId, status);
            return StatusCode(result.Code, result);
        }
    }
}
