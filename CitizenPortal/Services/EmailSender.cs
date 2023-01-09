using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

using static CitizenPortal.Models.Common.Common;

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
            string connectionStringEMS = _configuration.GetConnectionString("EMSDatabase");
            List<SiteDetails> LstsiteDetails = new List<SiteDetails>();

            using (SqlConnection connection = new SqlConnection(connectionStringEMS))
            {
                string SQLText = @"SELECT  KeyName, " +
                                 @"KeyValue " +
                                 @"FROM AAAA_ConfigSettings " +
                                 @"WHERE KeyName = 'SmtpFromEmail' " +
                                 @"OR KeyName = 'SmtpServer' " +
                                 @"OR KeyName = 'SmtpPort' " +
                                 @"OR KeyName = 'SmtpAuthenticationPassword' " +
                                 @"OR KeyName = 'SmtpAuthenticationUser'";

                SqlCommand cmd = new SqlCommand(SQLText, connection);

                connection.Open();

                SqlDataReader Reader = cmd.ExecuteReader();

                if (Reader.HasRows)
                {
                    while (Reader.Read())
                    {
                        SiteDetails siteDetailsObj = new SiteDetails();
                        siteDetailsObj.KeyName = Reader["KeyName"].ToString();
                        siteDetailsObj.KeyValue = Reader["KeyValue"].ToString();

                        LstsiteDetails.Add(siteDetailsObj);
                    }
                }

                connection.Close();
                connection.Dispose();
            }

            var smtpServer = LstsiteDetails.Where(x => x.KeyName == "SmtpServer").Select(x => x.KeyValue).FirstOrDefault();
            var smtpPort = int.Parse(LstsiteDetails.Where(x => x.KeyName == "SmtpPort").Select(x => x.KeyValue).FirstOrDefault());
            var smtpEnableSsl = bool.Parse(_configuration.GetSection("SMTP").GetSection("SMTP_EnableSsl").Value);
            var smtpUsername = LstsiteDetails.Where(x => x.KeyName == "SmtpAuthenticationUser").Select(x => x.KeyValue).FirstOrDefault();
            var smtpPassword = LstsiteDetails.Where(x => x.KeyName == "SmtpAuthenticationPassword").Select(x => x.KeyValue).FirstOrDefault();
            var smtpFromEmail = LstsiteDetails.Where(x => x.KeyName == "SmtpFromEmail").Select(x => x.KeyValue).FirstOrDefault();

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
