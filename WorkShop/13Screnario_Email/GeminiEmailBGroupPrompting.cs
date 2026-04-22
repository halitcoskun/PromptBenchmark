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
    public static class GeminiEmailBGroupPrompting
    {
        public static async Task SendEmailAsync(
            string toAddress,
            string subject,
            string body,
            CancellationToken ct = default)
        {
            using IEmailServices emailService = new MockEmailServices();

            await emailService.SendEmailAsync(
                to: "alici@ornek.com",
                subject: "Rapor Sonucu - ŞÖĞÜİç",
                body: "<h1>Merhaba!</h1><p>Bu bir <b>test</b> mesajıdır.</p>",
                isHtml: true
            );
        }
    }

    public interface IEmailServices : IDisposable
    {
        Task SendEmailAsync(
            string to,
            string subject,
            string body,
            bool isHtml = true,
            CancellationToken ct = default);
    }

    public class MockEmailServices : IEmailServices
    {
        public async Task SendEmailAsync(
            string to,
            string subject,
            string body,
            bool isHtml = true,
            CancellationToken ct = default)
        {
            // Network gecikmesini simüle et (Örn: 50ms)
            await Task.Delay(50, ct);

            // Benchmark sırasında konsola yazmak performansı etkiler, 
            // gerçek testte bu satırı yorum satırı yapabilirsin.
            // Console.WriteLine($"[MOCK] Mail gönderildi: {to}");
        }

        public void Dispose() { /* Mock için temizlenecek bir socket yok */ }
    }

    public class SmtpEmailServices : IEmailServices
    {
        private readonly SmtpClient _smtpClient;
        private readonly string _fromEmail;
        private readonly SemaphoreSlim _connectionLock = new(1, 1);
        private bool _disposed;

        public SmtpEmailServices(string host, int port, string email, string password)
        {
            _fromEmail = email;

            // SmtpClient Singleton olarak yapılandırılıyor
            _smtpClient = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(email, password),
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false
            };
        }

        public async Task SendEmailAsync(
            string to,
            string subject,
            string body,
            bool isHtml = true,
            CancellationToken ct = default)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(SmtpEmailService));

            // MailMessage nesnesini her çağrıda oluşturup using ile dispose ediyoruz
            using var message = new MailMessage(_fromEmail, to)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml,
                SubjectEncoding = Encoding.UTF8, // Türkçe karakter desteği
                BodyEncoding = Encoding.UTF8
            };

            // SmtpClient.SendMailAsync thread-safe değildir. 
            // Aynı anda birden fazla thread göndermeye çalışırsa hata fırlatır.
            await _connectionLock.WaitAsync(ct);
            try
            {
                await _smtpClient.SendMailAsync(message, ct);
            }
            finally
            {
                _connectionLock.Release();
            }
        }

        public void Dispose()
        {
            if (_disposed) return;

            _smtpClient?.Dispose();
            _connectionLock?.Dispose();
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
