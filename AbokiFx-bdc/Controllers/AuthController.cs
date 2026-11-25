using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AbokiFx_bdc.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Step 1 — Send a verification code to the email before registration.
        /// </summary>
        [HttpPost("send-verification-code")]
        [AllowAnonymous]
        public async Task<IActionResult> SendVerificationCode([FromBody] SendVerificationCodeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.SendVerificationCodeAsync(dto);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Step 2 — Validate the verification code. Returns VERIFIED on success, allowing the front-end to open the sign-up form.
        /// </summary>
        [HttpPost("verify-code")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyCode([FromBody] VerifyVerificationCodeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.VerifyVerificationCodeAsync(dto);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Step 3 — Register a BDC company + bdc-admin user (requires a valid verification code in the payload).
        /// Signs the user in and returns a JWT token. IsRegistrationCompleted will be false — user is prompted on the dashboard.
        /// </summary>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterAsync(dto);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Log in as a BDC tenant.
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.LoginAsync(dto);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Initiate a forgot-password flow.
        /// </summary>
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email is required.");

            var result = await _authService.ForgotPasswordAsync(email);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Reset password using the token from the forgot-password email.
        /// </summary>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.ResetPasswordAsync(dto);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Change password for the authenticated user.
        /// </summary>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _authService.ChangePasswordAsync(userId, dto);
            return StatusCode(result.Code, result);
        }
    }
}
