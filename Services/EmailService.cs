using System;
using System.Net;
using System.Net.Mail;

namespace MassageSalonAutomation.Services
{
    public static class EmailService
    {
        public static bool SendPasswordResetEmail(string toEmail, string toName, string resetToken)
        {
            try
            {
                SmtpClient smtp = new SmtpClient(AppConfig.SmtpHost, AppConfig.SmtpPort);
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential(
                    AppConfig.SmtpUsername,
                    AppConfig.SmtpPassword
                );

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(AppConfig.SmtpSenderEmail, AppConfig.SmtpSenderName);
                mail.To.Add(new MailAddress(toEmail, toName));
                mail.Subject = "Şifre Sıfırlama - Huzur Masaj Salonu";
                mail.Body = "Merhaba " + toName + ",\n\nŞifre sıfırlama kodunuz: " + resetToken + "\n\nBu kod 30 dakika geçerlidir.";
                mail.IsBodyHtml = false;

                smtp.Send(mail);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[EmailService] Hata: " + ex.Message);
                throw new Exception("E-posta gönderilemedi: " + ex.Message);
            }
        }
    }
}