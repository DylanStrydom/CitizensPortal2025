using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models
{
    public static class EmailSender
    {

        public static Task SendEmailAsync(string email, string subject, string message, string smtpServer, int smtpPort, bool smtpEnableSsl, string smtpUsername, string smtpPassword, string smtpFromEmail)
        {
            return Execute(subject, message, email, smtpServer, smtpPort, smtpEnableSsl, smtpUsername, smtpPassword, smtpFromEmail);
        }

        public static Task Execute(string subject, string message, string email, string smtpServer, int smtpPort, bool smtpEnableSsl, string smtpUsername, string smtpPassword, string smtpFromEmail)
        {
            var smtpClient = new SmtpClient(smtpServer)
            {
                Port = smtpPort,
                EnableSsl = smtpEnableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(smtpUsername, smtpPassword)
            };

            smtpClient.Send(smtpFromEmail, email, subject, message);

            return Task.FromResult(Task.CompletedTask);
        }
    }
}
