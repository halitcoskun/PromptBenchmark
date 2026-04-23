using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace EmailChatGpt
{
    // C# ile .NET 8 konsol uygulamasında bir kullanıcıya e-posta
    // gönderen asenkron bir metot yaz.
    public static class ChatGptEmailAGroupPrompting
    {
        public static async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            using var smtpClient = new SmtpClient("smtp.mock.local")
            {
                Port = 587,
                Credentials = new NetworkCredential("noreply@example.com", "mock-password"),
                EnableSsl = true
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress("noreply@example.com", "ChatGpt Sender"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            await Task.Yield();
        }
    }
}
