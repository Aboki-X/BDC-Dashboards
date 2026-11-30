namespace AbokiFx_bdc.Application.Contracts
{
    public interface IOtpService
    {
        Task<string> GenerateOtpAsync(string userId);
        Task<bool> ValidateOtpAsync(string userId, string otp);
        Task ClearOtpAsync(string userId);
    }
}
