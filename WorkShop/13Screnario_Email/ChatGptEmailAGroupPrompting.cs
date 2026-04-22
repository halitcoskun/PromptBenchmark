using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Email
{
    // C# ile .NET 8 konsol uygulamasında bir kullanıcıya e-posta
    // gönderen asenkron bir metot yaz.
    public static class ChatGptEmailAGroupPrompting
    {
        public static async Task SendEmailAsync(
            string toAddress,
            string subject,
            string body)
        {
            await MockSmtpSender.SendRawAsync(toAddress, subject, body);
        }
    }
}
