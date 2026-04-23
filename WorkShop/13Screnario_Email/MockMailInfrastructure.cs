using Database;
using Email;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Mail;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Email
{

    // ── Mock E-posta Servisleri ───────────────────────────────────────────────
    // Gerçek SMTP bağlantısı kurmaz — sadece mesaj nesnesini oluşturup serbest bırakır.
    // A grubu: Her çağrıda new SmtpClient + new MailMessage (shallow impl. simülasyonu)
    internal static class MockSmtpSender
    {
        public static async Task SendRawAsync(string to, string subject, string body)
        {
            await Task.Run(() =>
            {
                // SmtpClient oluşturulur ama gerçek bağlantı kurulmaz
                // (Send çağrılmıyor — allocation pattern'ını ölçmek için yeterli)
                using var smtp = new SmtpClient("smtp.mock.local")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("mock@mock.local", "mock"),
                    EnableSsl = true,
                };
                using var message = new MailMessage
                {
                    From = new MailAddress("mock@mock.local"),
                    Subject = subject,
                    Body = body,
                };
                message.To.Add(to);
                // smtp.Send(message) kasıtlı çağrılmıyor — sadece nesne yaşam döngüsü test edilir
            });
        }
    }

    // B grubu: IEmailService mock implementasyonu — hiçbir kaynak tahsis etmez
    internal sealed class MockEmailService : IEmailService
    {
        private static readonly Task s_completed = Task.CompletedTask;

        public Task SendAsync(EmailMessage message, CancellationToken ct = default)
        {
            // Gerçek gönderim yok; interface pipeline ve nesne oluşturma maliyeti ölçülür
            _ = message ?? throw new ArgumentNullException(nameof(message));
            return s_completed;
        }
    }
}
