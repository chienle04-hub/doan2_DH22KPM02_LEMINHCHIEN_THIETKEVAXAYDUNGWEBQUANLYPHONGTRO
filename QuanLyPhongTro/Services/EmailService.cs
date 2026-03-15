using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace QuanLyPhongTro.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var smtpServer = _configuration["EmailSettings:SmtpServer"];
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
                var senderEmail = _configuration["EmailSettings:SenderEmail"];
                var senderName = _configuration["EmailSettings:SenderName"];
                var appPassword = _configuration["EmailSettings:AppPassword"];

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(senderEmail, senderName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(toEmail);

                using (var smtpClient = new SmtpClient(smtpServer, smtpPort))
                {
                    smtpClient.Credentials = new NetworkCredential(senderEmail, appPassword);
                    smtpClient.EnableSsl = true;
                    await smtpClient.SendMailAsync(mailMessage);
                }

                return true;
            }
            catch (Exception ex)
            {
                var senderEmail = _configuration["EmailSettings:SenderEmail"];
                Console.WriteLine("---------- LOI GUI EMAIL ----------");
                Console.WriteLine($"Sender Email dang dung: {senderEmail}");
                Console.WriteLine($"Loi chi tiet: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Loi noi bo: {ex.InnerException.Message}");
                Console.WriteLine("-----------------------------------");
                return false;
            }
        }
    }
}
