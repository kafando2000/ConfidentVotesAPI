using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
namespace ConfidentVoteAPI.CommonServices
{
    /// <summary>
    /// service for sending a mail to one recipient 
    /// </summary>
    public interface IAppEmailSender
    {
        /// <summary>
        /// send a mail to a given recipient email
        /// </summary>
        /// <param name="toEmail">recipient email</param>
        /// <param name="subject">message subject</param>
        /// <param name="htmlMessage">message body that can be in html or just text</param>
        /// <returns>true if  successful </returns>
        /// <exception cref=""></exception>
        Task<bool> SendEmailAsync(string toEmail, string subject, string htmlMessage);
    }
    public class SmtpEmailSender : IAppEmailSender
    {
        /// <summary>
        /// settings need to be configured in appsettings.json
        /// for AppEmailSender to work properly
        /// </summary>
        private readonly EmailSettings settings;

        public SmtpEmailSender(IOptions<EmailSettings> options)
        {
            settings = options.Value;
        }
        /// <summary>
        /// send a mail to a given recipient email
        /// </summary>
        /// <param name="toEmail">recipient email</param>
        /// <param name="subject">message subject</param>
        /// <param name="htmlMessage">message body that can be in html or just text</param>
        /// <returns>true if  successful </returns>
        /// <exception cref=""></exception>
        public async Task<bool> SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var isSend = false;
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(
                    settings.SenderName,
                    settings.SenderEmail
                ));
                message.To.Add(MailboxAddress.Parse(email));
                message.Subject = subject;
                message.Body = new BodyBuilder { HtmlBody = htmlMessage }.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(
                    settings.SmtpHost,
                    settings.SmtpPort,
                    SecureSocketOptions.StartTls
                );
                await client.AuthenticateAsync(
                    settings.Username,
                settings.Password
                );
                var result = await client.SendAsync(new SmtpSendRequest(message));
                isSend = true;
                await client.DisconnectAsync(true);
            }
            catch (Exception e)
            {
                Console.WriteLine($" Error message : {e.Message}");
            }
            return isSend;
           
        }
    }
    public class EmailSettings
    {
        public string SenderName { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string SmtpHost { get; set; } = string.Empty;
        public int SmtpPort { get; set; } = 587; // Safe default
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}

