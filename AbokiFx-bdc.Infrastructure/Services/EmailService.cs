using AbokiFx_bdc.Application.Contracts;
using Microsoft.Extensions.Logging;

namespace AbokiFx_bdc.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;

        public EmailService(ILogger<EmailService> logger)
        {
            _logger = logger;
        }

        public Task SendEmailAsync(string toEmail, string subject, string body)
        {
            _logger.LogInformation("Sending email to {ToEmail}. Subject: {Subject}", toEmail, subject);
            // In production, integrate with SendGrid, Mailgun, AWS SES, or SMTP.
            return Task.CompletedTask;
        }

        public Task SendVerificationCodeEmailAsync(string toEmail, string code)
        {
            var subject = "AbokiFX BDC - Your Verification Code";
            var body = $"Welcome to AbokiFX BDC Platform.\nYour registration verification code is: {code}\nThis code expires in 15 minutes.";

            _logger.LogInformation("Verification code for {Email} is: [{Code}]", toEmail, code);
            return SendEmailAsync(toEmail, subject, body);
        }
    }
}
