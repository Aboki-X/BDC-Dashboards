using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Constants;
using AbokiFx_bdc.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly UserManager<AbokiFxUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger _logger;

        public AuthRepository(
            UserManager<AbokiFxUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = Log.ForContext<AuthRepository>();
        }

        public async Task<AbokiFxUser?> FindByEmailAsync(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                    return null;

                var normalizedEmail = email.Trim().ToLower();
                _logger.Information("Searching for user by email: {Email}", normalizedEmail);
                return await _userManager.FindByEmailAsync(normalizedEmail);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while searching for user by email: {Email}", email);
                throw;
            }
        }

        public async Task<AbokiFxUser?> FindByIdAsync(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                    return null;

                _logger.Information("Searching for user by ID: {UserId}", userId);
                return await _userManager.FindByIdAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while searching for user by ID: {UserId}", userId);
                throw;
            }
        }

        public async Task<bool> UserExistsByEmailAsync(string email)
        {
            try
            {
                var user = await FindByEmailAsync(email);
                return user != null;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error checking if user exists by email: {Email}", email);
                throw;
            }
        }

        public async Task<IList<string>> GetRolesAsync(AbokiFxUser user)
        {
            try
            {
                _logger.Information("Fetching roles for user: {Email}", user.Email);
                return await _userManager.GetRolesAsync(user);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching roles for user: {Email}", user.Email);
                throw;
            }
        }

        public async Task<bool> EnsureRoleAsync(string roleName)
        {
            try
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    _logger.Information("Role {Role} does not exist. Creating role...", roleName);
                    var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!result.Succeeded)
                    {
                        _logger.Warning("Failed to create role {Role}: {Errors}", roleName,
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                        return false;
                    }
                    _logger.Information("Role {Role} created successfully", roleName);
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error ensuring role exists: {Role}", roleName);
                throw;
            }
        }

        public async Task<IdentityResult> CreateUserAsync(AbokiFxUser user, string password)
        {
            try
            {
                _logger.Information("Creating user account for: {Email}", user.Email);
                var result = await _userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    _logger.Information("User account created successfully for: {Email}", user.Email);
                }
                else
                {
                    _logger.Warning("User creation failed for {Email}: {Errors}", user.Email,
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred during user creation for: {Email}", user.Email);
                throw;
            }
        }

        public async Task<IdentityResult> AssignRoleAsync(AbokiFxUser user, string roleName)
        {
            try
            {
                _logger.Information("Assigning role {Role} to user: {Email}", roleName, user.Email);
                await EnsureRoleAsync(roleName);
                var result = await _userManager.AddToRoleAsync(user, roleName);
                if (result.Succeeded)
                {
                    _logger.Information("Role {Role} assigned successfully to user: {Email}", roleName, user.Email);
                }
                else
                {
                    _logger.Warning("Failed to assign role {Role} to user {Email}: {Errors}", roleName, user.Email,
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error assigning role {Role} to user: {Email}", roleName, user.Email);
                throw;
            }
        }

        public async Task<bool> CheckPasswordAsync(AbokiFxUser user, string password)
        {
            try
            {
                _logger.Information("Verifying password for user: {Email}", user.Email);
                return await _userManager.CheckPasswordAsync(user, password);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error verifying password for user: {Email}", user.Email);
                throw;
            }
        }

        public async Task<ResponseDto<AbokiFxUser>> RegisterAdminUserAsync(RegisterDto model, string companyId)
        {
            try
            {
                var normalizedEmail = model.Email.Trim().ToLower();
                _logger.Information("Registering BDC Admin user for company {CompanyId} with email: {Email}", companyId, normalizedEmail);

                if (await UserExistsByEmailAsync(normalizedEmail))
                {
                    _logger.Warning("Registration rejected: User with email {Email} already exists", normalizedEmail);
                    return ResponseDto<AbokiFxUser>.Fail("A user with this email already exists.", 400);
                }

                await EnsureRoleAsync(RoleConstants.BdcAdmin);

                var adminUser = new AbokiFxUser
                {
                    UserName = normalizedEmail,
                    Email = normalizedEmail,
                    FirstName = !string.IsNullOrWhiteSpace(model.FirstName) ? model.FirstName.Trim() : model.CompanyName.Trim(),
                    LastName = !string.IsNullOrWhiteSpace(model.LastName) ? model.LastName.Trim() : "Admin",
                    PhoneNumber = model.PhoneNumber?.Trim(),
                    EmailConfirmed = true,
                    BdcCompanyId = companyId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                var userResult = await _userManager.CreateAsync(adminUser, model.Password);
                if (!userResult.Succeeded)
                {
                    var errors = string.Join(", ", userResult.Errors.Select(e => e.Description));
                    _logger.Warning("User creation failed for {Email}: {Errors}", normalizedEmail, errors);
                    return ResponseDto<AbokiFxUser>.Fail($"User registration failed: {errors}", 400);
                }

                var roleResult = await _userManager.AddToRoleAsync(adminUser, RoleConstants.BdcAdmin);
                if (!roleResult.Succeeded)
                {
                    _logger.Warning("Failed to assign role {Role} to user {Email}", RoleConstants.BdcAdmin, normalizedEmail);
                }

                _logger.Information("Admin user {UserId} created and assigned to company {CompanyId} successfully", adminUser.Id, companyId);
                return ResponseDto<AbokiFxUser>.Success(adminUser, "Admin user created successfully.", 201);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Unexpected error in RegisterAdminUserAsync for email: {Email}", model.Email);
                return ResponseDto<AbokiFxUser>.Fail("An unexpected error occurred while registering the admin user.", 500);
            }
        }

        public async Task<ResponseDto<AbokiFxUser>> ValidateCredentialsAsync(LoginDto dto)
        {
            try
            {
                var normalizedEmail = dto.Email.Trim().ToLower();
                _logger.Information("Validating login credentials for: {Email}", normalizedEmail);

                var user = await _userManager.FindByEmailAsync(normalizedEmail);
                if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                {
                    _logger.Warning("Invalid login credentials for: {Email}", normalizedEmail);
                    return ResponseDto<AbokiFxUser>.Fail("Invalid email or password.", 400);
                }

                if (!user.IsActive)
                {
                    _logger.Warning("Login rejected: Account is deactivated for user: {Email}", normalizedEmail);
                    return ResponseDto<AbokiFxUser>.Fail("Your account has been deactivated. Please contact support.", 403);
                }

                _logger.Information("Credentials validated successfully for: {Email}", normalizedEmail);
                return ResponseDto<AbokiFxUser>.Success(user, "Credentials validated successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error validating credentials for: {Email}", dto.Email);
                return ResponseDto<AbokiFxUser>.Fail("An error occurred during authentication.", 500);
            }
        }

        public async Task<ResponseDto<string>> ForgotPasswordAsync(string email)
        {
            try
            {
                var normalizedEmail = email.Trim().ToLower();
                _logger.Information("Processing forgot password request for: {Email}", normalizedEmail);

                var user = await _userManager.FindByEmailAsync(normalizedEmail);
                if (user == null)
                {
                    _logger.Information("Forgot password requested for non-existent email: {Email}", normalizedEmail);
                    return ResponseDto<string>.Success(string.Empty, "If your email is registered, a password reset token has been generated.");
                }

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                _logger.Information("Password reset token generated successfully for: {Email}", normalizedEmail);
                return ResponseDto<string>.Success(token, "Password reset token generated successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error processing forgot password request for: {Email}", email);
                return ResponseDto<string>.Fail("An error occurred while processing the forgot password request.", 500);
            }
        }

        public async Task<ResponseDto<string>> ResetPasswordAsync(ResetPasswordDto dto)
        {
            try
            {
                var normalizedEmail = dto.Email.Trim().ToLower();
                _logger.Information("Processing password reset for: {Email}", normalizedEmail);

                var user = await _userManager.FindByEmailAsync(normalizedEmail);
                if (user == null)
                {
                    _logger.Warning("Password reset attempt for non-existent email: {Email}", normalizedEmail);
                    return ResponseDto<string>.Fail("Invalid password reset request.", 400);
                }

                var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.Warning("Password reset failed for {Email}: {Errors}", normalizedEmail, errors);
                    return ResponseDto<string>.Fail(errors, 400);
                }

                _logger.Information("Password reset successfully for: {Email}", normalizedEmail);
                return ResponseDto<string>.Success("Password reset successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error resetting password for: {Email}", dto.Email);
                return ResponseDto<string>.Fail("An error occurred while resetting password.", 500);
            }
        }

        public async Task<ResponseDto<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto)
        {
            try
            {
                _logger.Information("Processing change password for user ID: {UserId}", userId);
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.Warning("Change password attempted for non-existent user ID: {UserId}", userId);
                    return ResponseDto<string>.Fail("User not found.", 404);
                }

                var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.Warning("Change password failed for user ID {UserId}: {Errors}", userId, errors);
                    return ResponseDto<string>.Fail(errors, 400);
                }

                _logger.Information("Password changed successfully for user ID: {UserId}", userId);
                return ResponseDto<string>.Success("Password changed successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error changing password for user ID: {UserId}", userId);
                return ResponseDto<string>.Fail("An error occurred while changing password.", 500);
            }
        }

        public async Task<ResponseDto<bool>> AssignRole(string username, string roleName)
        {
            try
            {
                var normalized = username.Trim().ToLower();
                _logger.Information("Assigning role {Role} to username/email: {Username}", roleName, normalized);

                var user = await _userManager.FindByNameAsync(normalized) ?? await _userManager.FindByEmailAsync(normalized);
                if (user == null)
                {
                    _logger.Warning("User not found for role assignment: {Username}", normalized);
                    return ResponseDto<bool>.Fail("User not found.", 404);
                }

                await EnsureRoleAsync(roleName);
                var result = await _userManager.AddToRoleAsync(user, roleName);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.Warning("Failed to assign role {Role} to user {Username}: {Errors}", roleName, normalized, errors);
                    return ResponseDto<bool>.Fail(errors, 400);
                }

                _logger.Information("Role {Role} assigned successfully to user: {Username}", roleName, normalized);
                return ResponseDto<bool>.Success(true, $"Role '{roleName}' assigned successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error assigning role {Role} to user: {Username}", roleName, username);
                return ResponseDto<bool>.Fail("An error occurred while assigning the role.", 500);
            }
        }

        public async Task<ResponseDto<AbokiFxUser>> VerifyEmailAsync(string email)
        {
            try
            {
                var normalizedEmail = email.Trim().ToLower();
                _logger.Information("Verifying email existence: {Email}", normalizedEmail);

                var user = await _userManager.FindByEmailAsync(normalizedEmail);
                return user != null
                    ? ResponseDto<AbokiFxUser>.Success(user, "Email verified successfully.")
                    : ResponseDto<AbokiFxUser>.Fail("No account found with this email address.", 404);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error verifying email: {Email}", email);
                return ResponseDto<AbokiFxUser>.Fail("An error occurred while verifying email.", 500);
            }
        }
    }
}
