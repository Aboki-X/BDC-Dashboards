using AbokiFx_bdc.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AbokiFx_bdc.Controllers
{
    [ApiController]
    [Route("api/bdc-sales")]
    [Authorize(Policy = "BdcUserPolicy")]
    public class BdcSalesController : ControllerBase
    {
        private readonly ISalesAndPickupService _salesService;

        public BdcSalesController(ISalesAndPickupService salesService)
        {
            _salesService = salesService;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpGet("transactions")]
        public async Task<IActionResult> GetTransactions([FromQuery] TransactionQueryFilter filter)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _salesService.GetOwnTransactionsAsync(userId, filter);
            return StatusCode(result.Code, result);
        }

        [HttpGet("transactions/{transactionId}")]
        public async Task<IActionResult> GetTransactionById(string transactionId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _salesService.GetOwnTransactionByIdAsync(userId, transactionId);
            return StatusCode(result.Code, result);
        }

        [HttpPost("pickups")]
        [Authorize(Policy = "BdcAdminPolicy")]
        public async Task<IActionResult> CreatePickup([FromBody] CreateCashPickupDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _salesService.CreatePickupRequestAsync(userId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpGet("pickups")]
        public async Task<IActionResult> GetPickups()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _salesService.GetOwnPickupsAsync(userId);
            return StatusCode(result.Code, result);
        }

        [HttpPost("pickups/{pickupId}/validate-release")]
        [Authorize(Policy = "BdcAdminPolicy")]
        public async Task<IActionResult> ValidateAndRelease(string pickupId, [FromBody] ValidateAndReleasePickupDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _salesService.ValidateAndReleaseAsync(userId, pickupId, dto);
            return StatusCode(result.Code, result);
        }
    }
}
