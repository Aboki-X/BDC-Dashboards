using AbokiFx_bdc.Application.Configs;
using AbokiFx_bdc.Application.Contracts;
using Microsoft.Extensions.Options;
using Serilog;
using System.Net;
using System.Net.Mail;

namespace AbokiFx_bdc.Application.Services
{
    public class EmailService : IEmailService
    {
        private readonly IOptions<ZeptoMailConfig> _zeptoMailOptions;
        private readonly ILogger _logger;

        public EmailService(IOptions<ZeptoMailConfig> zeptoMailOptions)
        {
            _zeptoMailOptions = zeptoMailOptions;
            _logger = Log.ForContext<EmailService>();
        }

        public async Task<bool> SendEmailAsync(string recipientEmail, string subject, string htmlContent, string plainContent = "")
        {
            try
            {
                var config = _zeptoMailOptions.Value;
                _logger.Information("Preparing to send email to {Recipient}. Subject: {Subject}", recipientEmail, subject);

                using var smtpClient = new SmtpClient(config.SmtpServer)
                {
                    Port = config.SmtpPort,
                    Credentials = new NetworkCredential(config.SmtpUser, config.SmtpPassword),
                    EnableSsl = true,
                };

                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(config.FromAddress, config.FromName),
                    Subject = subject,
                    Body = htmlContent,
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(recipientEmail);

                _logger.Information("Sending email to {Recipient} via ZeptoMail SMTP server {Server}:{Port}", recipientEmail, config.SmtpServer, config.SmtpPort);
                await smtpClient.SendMailAsync(mailMessage);
                _logger.Information("Email sent successfully to {Recipient}", recipientEmail);

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to send email to {Recipient} via ZeptoMail SMTP", recipientEmail);
                return false;
            }
        }

        public async Task<bool> SendVerificationCodeEmailAsync(string toEmail, string code)
        {
            try
            {
                var subject = "AbokiFX BDC - Your Verification Code";
                var body = $"<p>Welcome to AbokiFX BDC Platform.</p><p>Your registration verification code is: <strong>{code}</strong></p><p>This code expires in 15 minutes.</p>";

                _logger.Information("Sending verification code email to {Email}", toEmail);
                return await SendEmailAsync(toEmail, subject, body);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error while dispatching verification code email to {Email}", toEmail);
                return false;
            }
        }
    }
}
