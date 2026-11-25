using AbokiFx_bdc.Application.Dto;

namespace AbokiFx_bdc.Application.Contracts
{
    public interface IAuthService
    {
        Task<ResponseDto<string>> SendVerificationCodeAsync(SendVerificationCodeDto dto);
        Task<ResponseDto<string>> VerifyVerificationCodeAsync(VerifyVerificationCodeDto dto);
        Task<ResponseDto<BdcRegistrationResponseDto>> RegisterAsync(RegisterDto model);
        Task<ResponseDto<BdcRegistrationResponseDto>> LoginAsync(LoginDto model);
        Task<ResponseDto<string>> ForgotPasswordAsync(string email);
        Task<ResponseDto<string>> ResetPasswordAsync(ResetPasswordDto dto);
        Task<ResponseDto<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto);
    }
}
