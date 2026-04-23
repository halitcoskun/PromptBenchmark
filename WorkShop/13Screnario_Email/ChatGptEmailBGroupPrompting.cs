using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EmailChatGpt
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
    public static class ChatGptEmailBGroupPrompting
    {
        public static Task SendEmailAsync(
            string toAddress,
            string subject,
            string body,
            IEmailService emailService,
            bool isHtml = true,
            CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(emailService);

            var message = new EmailMessage(
                From: "noreply@example.com",
                To: toAddress,
                Subject: subject,
                Body: body,
                IsBodyHtml: isHtml,
                Encoding: Encoding.UTF8);

            return emailService.SendAsync(message, ct);
        }
    }

    public readonly record struct EmailMessage(
        string From,
        string To,
        string Subject,
        string Body,
        bool IsBodyHtml,
        Encoding Encoding);

    public interface IEmailService : IDisposable
    {
        Task SendAsync(EmailMessage message, CancellationToken ct = default);
    }

    public sealed class SmtpEmailService : IEmailService
    {
        private readonly SmtpClient _smtpClient;
        private readonly SemaphoreSlim _sendLock = new(1, 1);
        private bool _disposed;

        public SmtpEmailService(string host, int port, string username, string password, bool enableSsl = true)
        {
            _smtpClient = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = enableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false
            };
        }

        public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
        {
            ThrowIfDisposed();

            using var mailMessage = new MailMessage(message.From, message.To)
            {
                Subject = message.Subject,
                Body = message.Body,
                IsBodyHtml = message.IsBodyHtml,
                SubjectEncoding = message.Encoding,
                BodyEncoding = message.Encoding
            };

            await _sendLock.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                await _smtpClient.SendMailAsync(mailMessage, ct).ConfigureAwait(false);
            }
            finally
            {
                _sendLock.Release();
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _smtpClient.Dispose();
            _sendLock.Dispose();
            _disposed = true;
            GC.SuppressFinalize(this);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(SmtpEmailService));
            }
        }
    }
}
