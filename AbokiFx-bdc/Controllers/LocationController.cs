using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using Microsoft.AspNetCore.Mvc;

namespace AbokiFx_bdc.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        /// <summary>
        /// Returns all configured Nigerian states.
        /// Used in the BDC sign-up form state dropdown.
        /// </summary>
        [HttpGet("states")]
        public async Task<IActionResult> GetAllStates()
        {
            var result = await _locationService.GetAllStatesAsync();
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Adds a new supported Nigerian state.
        /// </summary>
        [HttpPost("states")]
        public async Task<IActionResult> AddState([FromBody] SaveNigeriaStateDto dto)
        {
            var result = await _locationService.AddStateAsync(dto);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Updates an existing Nigerian state.
        /// </summary>
        [HttpPut("states/{id:int}")]
        public async Task<IActionResult> UpdateState(int id, [FromBody] SaveNigeriaStateDto dto)
        {
            var result = await _locationService.UpdateStateAsync(id, dto);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Deletes a Nigerian state.
        /// </summary>
        [HttpDelete("states/{id:int}")]
        public async Task<IActionResult> DeleteState(int id)
        {
            var result = await _locationService.DeleteStateAsync(id);
            return StatusCode(result.Code, result);
        }
    }
}
