using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
namespace ConfidentVoteAPI.CommonServices
{
    /// <summary>
    /// service for sending mail messages to multiple recipients
    /// at once
    /// </summary>
    public interface IAppMultiEmailSender
    {
        /// <summary>
        /// send a mail to a given recipients' emails
        /// if any non-valid email is given it will be just ignored
        /// </summary>
        /// <param name="toEmails">recipients' emails</param>
        /// <param name="subject">message subject</param>
        /// <param name="htmlMessage">message body that can be in html or just text</param>
        /// <returns>true if  successful </returns>
        /// <exception cref=""></exception>
        Task<bool> SendAsync(List<string> toEmails, string subject, string htmlMessage);
    }
    public class SmtpMultiEmailSender : IAppMultiEmailSender
    {
        /// <summary>
        /// settings need to be configured in appsettings.json
        /// for AppEmailSender to work properly
        /// </summary>
        private readonly EmailSettings settings;

        public SmtpMultiEmailSender(IOptions<EmailSettings> options)
        {
            settings = options.Value;
        }
        
        /// <summary>
        /// send a mail to a given recipients' emails
        /// if non-valid email is given it will be just ignored
        /// </summary>
        /// <param name="toEmails">recipients' emails</param>
        /// <param name="subject">message subject</param>
        /// <param name="htmlMessage">message body that can be in html or just text</param>
        /// <returns>true if  successful </returns>
        /// <exception cref=""></exception>
        public async Task<bool> SendAsync(List<string> toEmails, string subject, string htmlMessage)
        {
            var isSend = false;
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(
                    settings.SenderName,
                    settings.SenderEmail
                ));
                // fill email list
                foreach(var email in toEmails ){
                    try
                    {
                        message.To.Add(MailboxAddress.Parse(email));
                    }
                    catch(Exception e)
                    {
                        Console.WriteLine($"could'nt add email : {e.Message}");
                    }
                    
                }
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
}

