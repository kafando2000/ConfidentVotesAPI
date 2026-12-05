using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
namespace AppUserAuthenticaiton{
    public interface IAppEmailSender
    {
        Task SendEmailAsync(string toEmail, string subject, string htmlMessage);
    }
    public class SmtpEmailSender : IAppEmailSender
    {
        private readonly EmailSettings settings;

        public SmtpEmailSender(IOptions<EmailSettings> options)
        {
            settings = options.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            Console.WriteLine($@"DEBUG HOST: [{settings.SmtpHost}] 
            | PORT: [{settings.SmtpPort}]");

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
                await client.SendAsync(new SmtpSendRequest(message));
                Console.WriteLine(" email sent successfully!");
                await client.DisconnectAsync(true);
            }
            catch (System.Exception e)
            {
                Console.WriteLine($" Error message : {e.Message}");
            }
           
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

