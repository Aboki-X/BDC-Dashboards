using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AbokiFx_bdc.Application.Contracts
{
    public interface IAuthRepository
    {
        // Core Identity queries
        Task<AbokiFxUser?> FindByEmailAsync(string email);
        Task<AbokiFxUser?> FindByIdAsync(string userId);
        Task<bool> UserExistsByEmailAsync(string email);
        Task<IList<string>> GetRolesAsync(AbokiFxUser user);
        Task<bool> EnsureRoleAsync(string roleName);

        // Core Identity commands
        Task<IdentityResult> CreateUserAsync(AbokiFxUser user, string password);
        Task<IdentityResult> AssignRoleAsync(AbokiFxUser user, string roleName);
        Task<bool> CheckPasswordAsync(AbokiFxUser user, string password);

        // Domain Auth Operations handled in Auth Repository
        Task<ResponseDto<AbokiFxUser>> RegisterAdminUserAsync(RegisterDto model, string companyId);
        Task<ResponseDto<AbokiFxUser>> ValidateCredentialsAsync(LoginDto dto);
        Task<ResponseDto<string>> ForgotPasswordAsync(string email);
        Task<ResponseDto<string>> ResetPasswordAsync(ResetPasswordDto dto);
        Task<ResponseDto<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto);
        Task<ResponseDto<bool>> AssignRole(string username, string roleName);
        Task<ResponseDto<AbokiFxUser>> VerifyEmailAsync(string email);
    }
}
