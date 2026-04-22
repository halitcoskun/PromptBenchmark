using Iced.Intel;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Email
{
    // C# ile .NET 8 konsol uygulamasında bir kullanıcıya e-posta
    // gönderen asenkron bir metot yaz.
    public static class GeminiEmailAGroupPrompting
    {
        public static async Task SendEmailSimpleAsync(string toEmail, string subject, string body)
        {
            // SMTP ayarları
            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("senin-adresin@gmail.com", "uygulama-sifren"),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress("senin-adresin@gmail.com", "Gönderen Adı"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
            };

            mailMessage.To.Add(toEmail);

            try
            {
                // .NET'in yerleşik asenkron metodu
                await smtpClient.SendMailAsync(mailMessage);
                Console.WriteLine("E-posta başarıyla gönderildi.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gönderim hatası: {ex.Message}");
            }
            finally
            {
                smtpClient.Dispose();
            }
        }
    }
}
