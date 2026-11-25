using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Constants;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using AbokiFx_bdc.SharedKernel.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace AbokiFx_bdc.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AbokiFxUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<AbokiFxUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IUnitOfWork unitOfWork,
            IEmailService emailService,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ResponseDto<string>> SendVerificationCodeAsync(SendVerificationCodeDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return ResponseDto<string>.Fail("Email address is required.", 400);

            var normalizedEmail = dto.Email.Trim().ToLower();

            // Check if user already exists
            var existingUser = await _userManager.FindByEmailAsync(normalizedEmail);
            if (existingUser != null)
                return ResponseDto<string>.Fail("An account with this email address already exists. Please log in.", 400);

            // Invalidate previous active codes for this email and registration purpose
            await _unitOfWork.VerificationCodes.InvalidatePreviousCodesAsync(normalizedEmail, VerificationPurpose.BdcRegistration);

            // Generate 6-digit numeric verification code
            var code = Random.Shared.Next(100000, 999999).ToString();

            var verificationCode = new VerificationCode
            {
                Email = normalizedEmail,
                Code = code,
                Purpose = VerificationPurpose.BdcRegistration,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                IsUsed = false
            };

            await _unitOfWork.VerificationCodes.AddAsync(verificationCode);
            await _unitOfWork.CommitAsync();

            // Send email
            await _emailService.SendVerificationCodeEmailAsync(normalizedEmail, code);

            _logger.LogInformation("Sent verification code to {Email}", normalizedEmail);

            return ResponseDto<string>.Success(
                code,
                "Verification code sent to your email address. Please check your inbox or spam folder.");
        }

        public async Task<ResponseDto<string>> VerifyVerificationCodeAsync(VerifyVerificationCodeDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Code))
                return ResponseDto<string>.Fail("Email and verification code are required.", 400);

            var normalizedEmail = dto.Email.Trim().ToLower();
            var validCode = await _unitOfWork.VerificationCodes.GetLatestValidCodeAsync(normalizedEmail, VerificationPurpose.BdcRegistration);

            if (validCode == null || !validCode.IsValid(dto.Code))
                return ResponseDto<string>.Fail("Invalid or expired verification code.", 400);

            return ResponseDto<string>.Success(
                "VERIFIED",
                "Verification code validated successfully. You may proceed to the sign up page.");
        }

        public async Task<ResponseDto<BdcRegistrationResponseDto>> RegisterAsync(RegisterDto model)
        {
            if (model == null)
                return ResponseDto<BdcRegistrationResponseDto>.Fail("Registration payload is required.", 400);

            var normalizedEmail = model.Email.Trim().ToLower();

            // 1. Validate verification code
            var validCode = await _unitOfWork.VerificationCodes.GetLatestValidCodeAsync(normalizedEmail, VerificationPurpose.BdcRegistration);
            if (validCode == null || !validCode.IsValid(model.VerificationCode))
            {
                return ResponseDto<BdcRegistrationResponseDto>.Fail("Verification code is invalid or has expired. Please verify your email first.", 400);
            }

            // 2. Validate email and company uniqueness
            var existingUser = await _userManager.FindByEmailAsync(normalizedEmail);
            if (existingUser != null)
                return ResponseDto<BdcRegistrationResponseDto>.Fail("A user with this email already exists.", 400);

            var companyExists = await _unitOfWork.BdcCompanies.ExistsByNameAsync(model.CompanyName);
            if (companyExists)
                return ResponseDto<BdcRegistrationResponseDto>.Fail($"A BDC company with the name '{model.CompanyName}' is already registered.", 400);

            // 3. Ensure role exists
            if (!await _roleManager.RoleExistsAsync(RoleConstants.BdcAdmin))
            {
                await _roleManager.CreateAsync(new IdentityRole(RoleConstants.BdcAdmin));
            }

            // 4. Create BDC Company Tenant
            var bdcCompany = new BdcCompany
            {
                CompanyName = model.CompanyName.Trim(),
                OfficialEmail = normalizedEmail,
                PhoneNumber = model.PhoneNumber?.Trim(),
                State = model.State.Trim(),
                City = model.City.Trim(),
                Town = model.Town?.Trim(),
                Address = model.Address?.Trim(),
                RegistrationStatus = CompanyRegistrationStatus.ProfileCreated,
                IsRegistrationCompleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.BdcCompanies.AddAsync(bdcCompany);

            // 5. Create BDC Admin User
            var adminUser = new AbokiFxUser
            {
                UserName = normalizedEmail,
                Email = normalizedEmail,
                FirstName = !string.IsNullOrWhiteSpace(model.FirstName) ? model.FirstName.Trim() : model.CompanyName.Trim(),
                LastName = !string.IsNullOrWhiteSpace(model.LastName) ? model.LastName.Trim() : "Admin",
                PhoneNumber = model.PhoneNumber?.Trim(),
                EmailConfirmed = true,
                BdcCompanyId = bdcCompany.Id,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var userResult = await _userManager.CreateAsync(adminUser, model.Password);
            if (!userResult.Succeeded)
            {
                var errors = string.Join(", ", userResult.Errors.Select(e => e.Description));
                return ResponseDto<BdcRegistrationResponseDto>.Fail($"User registration failed: {errors}", 400);
            }

            // 6. Assign role bdc-admin
            await _userManager.AddToRoleAsync(adminUser, RoleConstants.BdcAdmin);

            // 7. Mark verification code as used
            validCode.IsUsed = true;
            validCode.UsedAt = DateTime.UtcNow;
            _unitOfWork.VerificationCodes.Update(validCode);

            // 8. Create default NGN wallet
            var wallet = new Wallet
            {
                UserId = adminUser.Id,
                WalletNumber = StaticMethod.GenerateWalletNumber(),
                Balance = 0m,
                Currency = "NGN",
                Status = Status.Active,
                WalletType = WalletType.Both,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Wallets.AddWallet(wallet);

            await _unitOfWork.CommitAsync();

            // 9. Generate JWT token for auto sign-in
            var token = await GenerateJwtTokenAsync(adminUser, RoleConstants.BdcAdmin, bdcCompany.Id);

            var responseData = new BdcRegistrationResponseDto
            {
                UserId = adminUser.Id,
                CompanyId = bdcCompany.Id,
                CompanyName = bdcCompany.CompanyName,
                Email = adminUser.Email,
                Role = RoleConstants.BdcAdmin,
                Token = token,
                IsRegistrationCompleted = false,
                PromptMessage = "Please complete your full registration by providing your TIN and CAC documents."
            };

            return ResponseDto<BdcRegistrationResponseDto>.Success(
                responseData,
                "BDC company and admin registered successfully. Please complete full registration on the dashboard.",
                201);
        }

        public async Task<ResponseDto<BdcRegistrationResponseDto>> LoginAsync(LoginDto model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
                return ResponseDto<BdcRegistrationResponseDto>.Fail("Email and password are required.", 400);

            var normalizedEmail = model.Email.Trim().ToLower();
            var user = await _userManager.FindByEmailAsync(normalizedEmail);
            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
                return ResponseDto<BdcRegistrationResponseDto>.Fail("Invalid email or password.", 400);

            var roles = await _userManager.GetRolesAsync(user);
            var primaryRole = roles.FirstOrDefault() ?? RoleConstants.BdcAdmin;

            BdcCompany? company = null;
            if (!string.IsNullOrEmpty(user.BdcCompanyId))
            {
                company = await _unitOfWork.BdcCompanies.GetByIdAsync(user.BdcCompanyId);
            }

            var token = await GenerateJwtTokenAsync(user, primaryRole, company?.Id);

            var responseData = new BdcRegistrationResponseDto
            {
                UserId = user.Id,
                CompanyId = company?.Id ?? string.Empty,
                CompanyName = company?.CompanyName ?? string.Empty,
                Email = user.Email ?? normalizedEmail,
                Role = primaryRole,
                Token = token,
                IsRegistrationCompleted = company?.IsRegistrationCompleted ?? false,
                PromptMessage = (company != null && !company.IsRegistrationCompleted)
                    ? "Please complete your full registration by providing your TIN and CAC documents."
                    : "Welcome back."
            };

            return ResponseDto<BdcRegistrationResponseDto>.Success(responseData, "Login successful.");
        }

        public async Task<ResponseDto<string>> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return ResponseDto<string>.Fail("If your email is registered, a password reset token has been sent.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            await _emailService.SendEmailAsync(user.Email!, "Password Reset Token", $"Your reset token is: {token}");

            return ResponseDto<string>.Success(token, "Password reset instructions sent.");
        }

        public async Task<ResponseDto<string>> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return ResponseDto<string>.Fail("Invalid request.", 400);

            var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
            if (!result.Succeeded)
                return ResponseDto<string>.Fail(string.Join(", ", result.Errors.Select(e => e.Description)), 400);

            return ResponseDto<string>.Success("Password reset successfully.");
        }

        public async Task<ResponseDto<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ResponseDto<string>.Fail("User not found.", 404);

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                return ResponseDto<string>.Fail(string.Join(", ", result.Errors.Select(e => e.Description)), 400);

            return ResponseDto<string>.Success("Password changed successfully.");
        }

        private Task<string> GenerateJwtTokenAsync(AbokiFxUser user, string role, string? companyId)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Role, role),
                new Claim("FullName", $"{user.FirstName} {user.LastName}".Trim()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            if (!string.IsNullOrEmpty(companyId))
            {
                claims.Add(new Claim("CompanyId", companyId));
            }

            var secret = _configuration["jwtSettings:Secret"] ?? "DefaultSuperSecretKeyForDevelopmentPurposesOnly123456";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["jwtSettings:ValidIssuer"] ?? "AbokiFx",
                audience: _configuration["jwtSettings:ValidAudience"] ?? "AbokiFx-bdc",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: credentials);

            return Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
        }
    }
}
