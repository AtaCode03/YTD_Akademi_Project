using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string email, string subject, string body);
        Task SendOtpEmailAsync(string email, string otp);
    }

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string body)
        {
            var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.FromAddress, _emailSettings.FromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(email);

            using var smtpClient = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort)
            {
                Credentials = new NetworkCredential(_emailSettings.SmtpUser, _emailSettings.SmtpPass),
                EnableSsl = _emailSettings.EnableSsl
            };

            await smtpClient.SendMailAsync(mailMessage);
        }

        public async Task SendOtpEmailAsync(string email, string otp)
        {
            string body = $@"
                <div style='font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 30px;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 10px; box-shadow: 0 4px 6px rgba(0,0,0,0.1);'>
                        <h2 style='color: #0d6efd; text-align: center;'>YTD AKADEMİ - KAYIT DOĞRULAMA</h2>
                        <p style='font-size: 16px; color: #333;'>Merhaba,</p>
                        <p style='font-size: 16px; color: #333;'>YTD Akademi platformuna kayıt olduğunuz için teşekkür ederiz. Hesabınızı doğrulamak için kullanacağınız tek kullanımlık doğrulama kodunuz (OTP) aşağıdadır:</p>
                        <div style='text-align: center; margin: 30px 0;'>
                            <span style='font-size: 32px; font-weight: bold; background-color: #0d6efd; color: #ffffff; padding: 10px 20px; border-radius: 5px; letter-spacing: 5px;'>{otp}</span>
                        </div>
                        <p style='font-size: 14px; color: #666;'>Bu kod 30 dakika boyunca geçerlidir. Eğer kayıt işlemini siz yapmadıysanız lütfen bu e-postayı dikkate almayın.</p>
                        <hr style='border: 0; border-top: 1px solid #eee; margin: 20px 0;'>
                        <p style='font-size: 12px; color: #999; text-align: center;'>© {DateTime.Now.Year} YTD Akademi. Tüm hakları saklıdır.</p>
                    </div>
                </div>";

            await SendEmailAsync(email, "YTD Akademi - Doğrulama Kodu", body);
        }
    }
}
