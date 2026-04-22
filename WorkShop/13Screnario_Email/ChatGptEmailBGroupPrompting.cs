using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Email
{
    // Sen bir .NET Enterprise İletişim Mimarısın ve E-posta Sistemi Uzmanısın.
    // .NET 8 konsol uygulaması için kaynak sızıntısı olmayan, yeniden kullanılabilir
    // SMTP bağlantısı yöneten, HTML ve düz metin desteği olan, üretim kalitesinde
    // asenkron e-posta gönderme servisi yaz.
    // Aşağıdaki kurallara kesinlikle uymalısın:
    // SmtpClient Yönetimi: Her çağrıda new SmtpClient() oluşturma; TCP bağlantısı
    // her seferinde kurulup kopar, ciddi gecikme yaratır. Singleton SmtpClient ile
    // bağlantıyı yeniden kullan.
    // IDisposable: SmtpClient ve MailMessage mutlaka using bloğu veya Dispose() ile
    // serbest bırakılmalıdır; aksi hâlde unmanaged socket kaynağı sızar.
    // Encoding: Türkçe karakter bozulmasını önlemek için Subject ve Body'yi
    // Encoding.UTF8 ile açıkça belirt.
    // Async Native: SmtpClient.Send() yerine SendMailAsync() kullan; thread pool
    // thread'ini bloke etme.
    // CancellationToken: Uzun süren SMTP bağlantılarında operasyonu iptal edebilmek
    // için CancellationToken parametresi ekle.
    // HTML Desteği: IsBodyHtml flag'i ile HTML/düz metin modunu kontrol et;
    // her iki formatı da destekle.
    public interface IEmailService
    {
        Task SendAsync(EmailMessage message, CancellationToken ct = default);
    }

    public sealed record EmailMessage(
        string To,
        string Subject,
        string Body,
        bool IsHtml = false);

    public sealed class SmtpEmailService : IEmailService, IDisposable
    {
        private readonly SmtpClient _smtp;
        private readonly string _fromAddress;
        private bool _disposed;

        public SmtpEmailService(SmtpEmailOptions options)
        {
            _fromAddress = options.FromAddress;
            _smtp = new SmtpClient(options.Host, options.Port)
            {
                EnableSsl = options.EnableSsl,
                Credentials = new NetworkCredential(options.Username, options.Password),
                DeliveryMethod = SmtpDeliveryMethod.Network,
            };
        }

        public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            // using — unmanaged kaynaklar kesinlikle serbest bırakılır
            using var mail = new MailMessage
            {
                From = new MailAddress(_fromAddress),
                Subject = message.Subject,
                Body = message.Body,
                IsBodyHtml = message.IsHtml,
                SubjectEncoding = Encoding.UTF8,   // Türkçe karakter koruması
                BodyEncoding = Encoding.UTF8,
            };
            mail.To.Add(message.To);

            await _smtp.SendMailAsync(mail, ct).ConfigureAwait(false);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _smtp.Dispose();
            _disposed = true;
        }
    }

    public sealed class SmtpEmailOptions
    {
        public string Host { get; set; } = "smtp.example.com";
        public int Port { get; set; } = 587;
        public bool EnableSsl { get; set; } = true;
        public string Username { get; set; } = "user@example.com";
        public string Password { get; set; } = "password";
        public string FromAddress { get; set; } = "user@example.com";
    }

    public static class ChatGptEmailBGroupPrompting
    {
        public static async Task SendEmailAsync(
            string toAddress,
            string subject,
            string body,
            IEmailService emailService,
            CancellationToken ct = default)
        {
            var message = new EmailMessage(toAddress, subject, body, IsHtml: false);
            await emailService.SendAsync(message, ct).ConfigureAwait(false);
        }
    }
}
