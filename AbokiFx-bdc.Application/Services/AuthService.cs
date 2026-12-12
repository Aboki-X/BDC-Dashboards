using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Constants;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using AbokiFx_bdc.SharedKernel.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AbokiFx_bdc.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly IOtpService _otpService;
        private readonly IMemoryCache _memoryCache;
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;

        public AuthService(
            IAuthRepository authRepository,
            IUnitOfWork unitOfWork,
            IEmailService emailService,
            IOtpService otpService,
            IMemoryCache memoryCache,
            IConfiguration configuration)
        {
            _authRepository = authRepository;
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _otpService = otpService;
            _memoryCache = memoryCache;
            _configuration = configuration;
            _logger = Log.ForContext<AuthService>();
        }

        public async Task<ResponseDto<string>> SendVerificationCodeAsync(SendVerificationCodeDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Email))
                {
                    _logger.Warning("SendVerificationCodeAsync failed: Email address is empty");
                    return ResponseDto<string>.Fail("Email address is required.", StatusCodes.Status400BadRequest);
                }

                var normalizedEmail = dto.Email.Trim().ToLower();
                _logger.Information("Sending verification code to: {Email}", normalizedEmail);

                // Check if user already exists
                var userExists = await _authRepository.UserExistsByEmailAsync(normalizedEmail);
                if (userExists)
                {
                    _logger.Warning("SendVerificationCodeAsync failed: Account already exists for {Email}", normalizedEmail);
                    return ResponseDto<string>.Fail("An account with this email address already exists. Please log in.", StatusCodes.Status400BadRequest);
                }

                var code = await _otpService.GenerateOtpAsync(normalizedEmail);

                // Send code via email service
                var emailSent = await _emailService.SendVerificationCodeEmailAsync(dto.Email, code);
                if (!emailSent)
                {
                    _logger.Warning("Failed to deliver verification email to: {Email}", normalizedEmail);
                }

                _logger.Information("Verification code successfully generated and dispatched to: {Email}", normalizedEmail);
                return ResponseDto<string>.Success(
                    null,
                    "Verification code sent to your email address. Please check your inbox or spam folder.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while sending verification code to {Email}", dto.Email);
                return ResponseDto<string>.Fail("An error occurred while processing your request. Please try again later.", StatusCodes.Status500InternalServerError);
            }
        }

        public async Task<ResponseDto<string>> VerifyVerificationCodeAsync(VerifyVerificationCodeDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Code))
                {
                    _logger.Warning("VerifyVerificationCodeAsync failed: Email or Code is empty");
                    return ResponseDto<string>.Fail("Email and verification code are required.", StatusCodes.Status400BadRequest);
                }

                var normalizedEmail = dto.Email.Trim().ToLower();
                _logger.Information("Validating verification code for: {Email}", normalizedEmail);

                var isValid = await _otpService.ValidateOtpAsync(normalizedEmail, dto.Code);
                if (!isValid)
                {
                    _logger.Warning("Invalid verification attempt for {Email} with code {Code}", normalizedEmail, dto.Code);
                    return ResponseDto<string>.Fail("Invalid or expired verification code.", StatusCodes.Status400BadRequest);
                }

                // Store verified email status in memory cache for 15 minutes to allow registration form completion
                var cacheKey = $"verified_email_{normalizedEmail}";
                _memoryCache.Set(cacheKey, true, TimeSpan.FromMinutes(15));

                // Clear the used OTP
                await _otpService.ClearOtpAsync(normalizedEmail);

                _logger.Information("Email {Email} verified successfully", normalizedEmail);
                return ResponseDto<string>.Success(
                    null,
                    "Verification code validated successfully. You may proceed to the registration form.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while verifying code for {Email}", dto.Email);
                return ResponseDto<string>.Fail("An error occurred while processing your request. Please try again later.", StatusCodes.Status500InternalServerError);
            }
        }

        public async Task<ResponseDto<BdcRegistrationResponseDto>> RegisterAsync(RegisterDto model)
        {
            try
            {
                if (model == null)
                {
                    _logger.Warning("Registration attempt with null payload");
                    return ResponseDto<BdcRegistrationResponseDto>.Fail("Registration payload is required.", StatusCodes.Status400BadRequest);
                }

                var normalizedEmail = model.Email.Trim().ToLower();
                _logger.Information("Starting registration process for company: {CompanyName}, Admin Email: {Email}", model.CompanyName, normalizedEmail);

                // 1. Verify that email has been validated via OTP
                var cacheKey = $"verified_email_{normalizedEmail}";
                var isVerified = false;

                if (_memoryCache.TryGetValue(cacheKey, out bool cachedVerified) && cachedVerified)
                {
                    isVerified = true;
                    _memoryCache.Remove(cacheKey); // Consume verification token
                }
                else if (!string.IsNullOrWhiteSpace(model.VerificationCode))
                {
                    isVerified = await _otpService.ValidateOtpAsync(normalizedEmail, model.VerificationCode);
                    if (isVerified)
                    {
                        await _otpService.ClearOtpAsync(normalizedEmail);
                    }
                }

                if (!isVerified)
                {
                    _logger.Warning("Registration attempt blocked for {Email}: email not verified.", normalizedEmail);
                    return ResponseDto<BdcRegistrationResponseDto>.Fail(
                        "Email verification required. Please verify your email before registering.",
                        StatusCodes.Status400BadRequest);
                }

                // 2. Uniqueness checks
                if (await _authRepository.UserExistsByEmailAsync(normalizedEmail))
                {
                    _logger.Warning("Registration rejected: User with email {Email} already exists", normalizedEmail);
                    return ResponseDto<BdcRegistrationResponseDto>.Fail("A user with this email already exists.", StatusCodes.Status400BadRequest);
                }

                var companyExists = await _unitOfWork.BdcCompanies.ExistsByNameAsync(model.CompanyName.Trim());
                if (companyExists)
                {
                    _logger.Warning("Registration rejected: Company name '{CompanyName}' already exists", model.CompanyName);
                    return ResponseDto<BdcRegistrationResponseDto>.Fail(
                        $"A BDC company with the name '{model.CompanyName}' is already registered.",
                        StatusCodes.Status400BadRequest);
                }

                // 3. Create BDC Company Tenant
                _logger.Information("Creating BDC company record for {CompanyName}", model.CompanyName);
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
                await _unitOfWork.CommitAsync();

                // 4. Create BDC Admin User handled in Auth Repository
                _logger.Information("Creating BDC admin user via AuthRepository for company ID: {CompanyId}", bdcCompany.Id);
                var adminUserResult = await _authRepository.RegisterAdminUserAsync(model, bdcCompany.Id);
                if (!adminUserResult.IsSuccess || adminUserResult.Data == null)
                {
                    _logger.Error("Failed to register admin user for company {CompanyId}: {Message}", bdcCompany.Id, adminUserResult.Message);
                    return ResponseDto<BdcRegistrationResponseDto>.Fail(adminUserResult.Message, adminUserResult.Code);
                }

                var adminUser = adminUserResult.Data;

                // 5. Create Company Account Wallet (NOT tied to the user)
                _logger.Information("Creating dedicated Company Account Wallet for company ID: {CompanyId}", bdcCompany.Id);
                var companyWallet = new Wallet
                {
                    BdcCompanyId = bdcCompany.Id,
                    UserId = null, // Explicitly not tied to the user; this is a company account wallet
                    WalletNumber = StaticMethod.GenerateWalletNumber(),
                    Balance = 0m,
                    Currency = "NGN",
                    Status = Status.Active,
                    WalletType = WalletType.Both,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Wallets.AddWallet(companyWallet);
                await _unitOfWork.CommitAsync();

                // 6. Generate JWT token for auto sign-in
                var roles = await _authRepository.GetRolesAsync(adminUser);
                var primaryRole = roles.FirstOrDefault() ?? RoleConstants.BdcAdmin;
                var token = await GenerateJwtTokenAsync(adminUser, primaryRole, bdcCompany.Id);

                var responseData = new BdcRegistrationResponseDto
                {
                    UserId = adminUser.Id,
                    CompanyId = bdcCompany.Id,
                    CompanyName = bdcCompany.CompanyName,
                    Email = adminUser.Email ?? normalizedEmail,
                    Role = primaryRole,
                    Token = token,
                    IsRegistrationCompleted = false,
                    PromptMessage = "Please complete your full registration by providing your TIN and CAC documents."
                };

                _logger.Information("BDC Company {CompanyId} registered successfully with admin {UserId} and company wallet {WalletId}",
                    bdcCompany.Id, adminUser.Id, companyWallet.Id);

                return ResponseDto<BdcRegistrationResponseDto>.Success(
                    responseData,
                    "BDC company, admin, and company wallet registered successfully. Please complete full registration on the dashboard.",
                    StatusCodes.Status201Created);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Unexpected error occurred during registration for company {CompanyName}", model?.CompanyName);
                return ResponseDto<BdcRegistrationResponseDto>.Fail("An unexpected error occurred during registration. Please try again later.", StatusCodes.Status500InternalServerError);
            }
        }

        public async Task<ResponseDto<BdcRegistrationResponseDto>> LoginAsync(LoginDto model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
                {
                    _logger.Warning("Login rejected: Missing email or password");
                    return ResponseDto<BdcRegistrationResponseDto>.Fail("Email and password are required.", StatusCodes.Status400BadRequest);
                }

                _logger.Information("Processing login for: {Email}", model.Email);

                // Auth validation handled in Auth Repository
                var authResult = await _authRepository.ValidateCredentialsAsync(model);
                if (!authResult.IsSuccess || authResult.Data == null)
                {
                    _logger.Warning("Login failed for {Email}: {Message}", model.Email, authResult.Message);
                    return ResponseDto<BdcRegistrationResponseDto>.Fail(authResult.Message, authResult.Code);
                }

                var user = authResult.Data;
                var roles = await _authRepository.GetRolesAsync(user);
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
                    Email = user.Email ?? model.Email.Trim().ToLower(),
                    Role = primaryRole,
                    Token = token,
                    IsRegistrationCompleted = company?.IsRegistrationCompleted ?? false,
                    PromptMessage = (company != null && !company.IsRegistrationCompleted)
                        ? "Please complete your full registration by providing your TIN and CAC documents."
                        : "Welcome back."
                };

                _logger.Information("User {UserId} logged in successfully", user.Id);
                return ResponseDto<BdcRegistrationResponseDto>.Success(responseData, "Login successful.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred during login for {Email}", model?.Email);
                return ResponseDto<BdcRegistrationResponseDto>.Fail("An error occurred during login. Please try again later.", StatusCodes.Status500InternalServerError);
            }
        }

        public async Task<ResponseDto<string>> ForgotPasswordAsync(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    _logger.Warning("ForgotPasswordAsync: Email is required");
                    return ResponseDto<string>.Fail("Email is required.", StatusCodes.Status400BadRequest);
                }

                var normalizedEmail = email.Trim().ToLower();
                _logger.Information("Processing forgot password request for: {Email}", normalizedEmail);

                // Handled in Auth Repository
                var result = await _authRepository.ForgotPasswordAsync(normalizedEmail);
                if (!result.IsSuccess)
                    return result;

                if (!string.IsNullOrEmpty(result.Data))
                {
                    await _emailService.SendEmailAsync(
                        normalizedEmail,
                        "AbokiFX BDC - Password Reset Token",
                        $"<p>You requested a password reset. Your reset token is: <strong>{result.Data}</strong></p>");
                }

                _logger.Information("Forgot password instructions dispatched for: {Email}", normalizedEmail);
                return ResponseDto<string>.Success(null, "If your email is registered, password reset instructions have been sent.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error during forgot password process for {Email}", email);
                return ResponseDto<string>.Fail("An error occurred while processing your request.", StatusCodes.Status500InternalServerError);
            }
        }

        public async Task<ResponseDto<string>> ResetPasswordAsync(ResetPasswordDto dto)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Token) || string.IsNullOrWhiteSpace(dto.NewPassword))
                {
                    _logger.Warning("ResetPasswordAsync: Missing required parameters");
                    return ResponseDto<string>.Fail("Email, token, and new password are required.", StatusCodes.Status400BadRequest);
                }

                _logger.Information("Processing reset password for: {Email}", dto.Email);
                return await _authRepository.ResetPasswordAsync(dto);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error during reset password for {Email}", dto?.Email);
                return ResponseDto<string>.Fail("An error occurred while resetting password.", StatusCodes.Status500InternalServerError);
            }
        }

        public async Task<ResponseDto<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId) || dto == null || string.IsNullOrWhiteSpace(dto.CurrentPassword) || string.IsNullOrWhiteSpace(dto.NewPassword))
                {
                    _logger.Warning("ChangePasswordAsync: Missing required parameters for user ID: {UserId}", userId);
                    return ResponseDto<string>.Fail("Current password and new password are required.", StatusCodes.Status400BadRequest);
                }

                _logger.Information("Processing change password for user ID: {UserId}", userId);
                return await _authRepository.ChangePasswordAsync(userId, dto);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error changing password for user ID: {UserId}", userId);
                return ResponseDto<string>.Fail("An error occurred while changing password.", StatusCodes.Status500InternalServerError);
            }
        }

        private async Task<string> GenerateJwtTokenAsync(AbokiFxUser user, string role, string? companyId)
        {
            try
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                    new Claim("FullName", $"{user.FirstName} {user.LastName}".Trim()),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                var roles = await _authRepository.GetRolesAsync(user);
                if (roles.Any())
                {
                    foreach (var r in roles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, r));
                    }
                }
                else if (!string.IsNullOrEmpty(role))
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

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

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error generating JWT token for user ID: {UserId}", user.Id);
                throw;
            }
        }
    }
}
