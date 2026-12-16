using AbokiFx_bdc.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AbokiFx_bdc.Controllers
{
    [ApiController]
    [Route("api/bdc-rates")]
    [Authorize(Policy = "BdcUserPolicy")]
    public class BdcFxRateController : ControllerBase
    {
        private readonly IFxRateService _fxRateService;

        public BdcFxRateController(IFxRateService fxRateService)
        {
            _fxRateService = fxRateService;
        }

        private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpGet("benchmark")]
        public async Task<IActionResult> GetBenchmark([FromQuery] string currencyPair = "USD/NGN")
        {
            var result = await _fxRateService.GetCurrentBenchmarkAsync(currencyPair);
            return StatusCode(result.Code, result);
        }

        [HttpPost("validate")]
        public async Task<IActionResult> ValidateProposedRate([FromBody] ProposeFxRateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _fxRateService.ValidateProposedRateAsync(userId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpPost("publish")]
        [Authorize(Policy = "BdcAdminPolicy")]
        public async Task<IActionResult> PublishRate([FromBody] ProposeFxRateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _fxRateService.PublishRateAsync(userId, dto);
            return StatusCode(result.Code, result);
        }

        [HttpGet("current")]
        public async Task<IActionResult> GetCurrentRate([FromQuery] string currencyPair = "USD/NGN")
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _fxRateService.GetOwnCurrentRateAsync(userId, currencyPair);
            return StatusCode(result.Code, result);
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetOwnHistory([FromQuery] string currencyPair = "USD/NGN")
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _fxRateService.GetOwnRateHistoryAsync(userId, currencyPair);
            return StatusCode(result.Code, result);
        }
    }
}
