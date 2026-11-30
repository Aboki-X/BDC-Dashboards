namespace AbokiFx_bdc.Application.Contracts
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string recipientEmail, string subject, string htmlContent, string plainContent = "");
        Task<bool> SendVerificationCodeEmailAsync(string toEmail, string code);
    }
}
