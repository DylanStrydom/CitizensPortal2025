using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;

using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace CitizenPortal.Services
{
    public class EmailSender : IEmailSender
    {

        private IConfiguration _configuration;
        public EmailSender(IConfiguration iConfig)
        {
            _configuration = iConfig;
        }

        public Task SendEmailAsync(string email, string subject, string message)
        {
            return Execute(subject, message, email);
        }

        public Task Execute(string subject, string message, string email)
        {
            try
            {
                var smtpServer = _configuration.GetSection("SMTP").GetSection("SMTP_Server").Value;
                var smtpPort = int.Parse(_configuration.GetSection("SMTP").GetSection("SMTP_Port").Value);
                var smtpEnableSsl = bool.Parse(_configuration.GetSection("SMTP").GetSection("SMTP_EnableSsl").Value);
                var smtpUsername = _configuration.GetSection("SMTP").GetSection("SMTP_Username").Value;
                var smtpPassword = _configuration.GetSection("SMTP").GetSection("SMTP_Password").Value;
                var smtpFromEmail = _configuration.GetSection("SMTP").GetSection("SMTP_FromEmail").Value;

                var smtpClient = new SmtpClient(smtpServer)
                {
                    Port = smtpPort,
                    EnableSsl = smtpEnableSsl,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword)
                };

                smtpClient.Send(smtpFromEmail, email, subject, message);
            }
            catch
            {

            }

            return Task.FromResult(Task.CompletedTask);
        }
    }
}
