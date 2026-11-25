using AbokiFx_bdc.Application.Contracts;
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
        /// Returns all 36 Nigerian states + FCT (with LGAs if seeded).
        /// Used in the BDC sign-up form state dropdown.
        /// </summary>
        [HttpGet("states")]
        public async Task<IActionResult> GetAllStates()
        {
            var result = await _locationService.GetAllStatesAsync();
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Returns a single state with its LGAs.
        /// </summary>
        [HttpGet("states/{stateId:int}")]
        public async Task<IActionResult> GetState(int stateId)
        {
            var result = await _locationService.GetStateByIdAsync(stateId);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Returns all LGAs for a given state.
        /// </summary>
        [HttpGet("states/{stateId:int}/lgas")]
        public async Task<IActionResult> GetLgas(int stateId)
        {
            var result = await _locationService.GetLgasByStateIdAsync(stateId);
            return StatusCode(result.Code, result);
        }
    }
}
