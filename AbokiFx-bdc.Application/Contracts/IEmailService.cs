namespace AbokiFx_bdc.Application.Contracts
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendVerificationCodeEmailAsync(string toEmail, string code);
    }
}
