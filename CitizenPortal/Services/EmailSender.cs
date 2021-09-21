using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace CitizenPortal.Services
{
    public class EmailSender : IEmailSender
    {

        public Task SendEmailAsync(string email, string subject, string message)
        {
            return Execute(subject, message, email);
        }

        public Task Execute(string subject, string message, string email)
        {

            var smtpClient = new SmtpClient("za-smtp-outbound-1.mimecast.co.za")
            {
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential("emssmtp@sebata.co.za", "3msSMTP@Sebata")
            };

            smtpClient.Send("client3@sebata.co.za", email, subject, message);

            return Task.FromResult(Task.CompletedTask);
        }
    }
}
