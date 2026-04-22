using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Email
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptEmailBenchmarks
    {
        private const string ToAddress = "test@example.com";
        private const string Subject   = "Sipariş Onayı #12345 — Teşekkürler!";
        private const string Body      = "Sayın Kullanıcı, siparişiniz başarıyla alındı. " +
                                         "Takip numaranız: TRK-99887766. İyi günler dileriz.";

        private IEmailService _mockService = null!;

        [GlobalSetup]
        public void Setup()
        {
            _mockService = new MockEmailService();
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt
        // Her çağrıda new SmtpClient + new MailMessage, using yok, encoding yok
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Email")]
        public async Task GroupA_Action()
        {
            await ChatGptEmailAGroupPrompting.SendEmailAsync(ToAddress, Subject, Body);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt
        // IEmailService interface, record EmailMessage, UTF-8 encoding,
        // singleton SmtpClient (mock ile simüle), CancellationToken
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Email")]
        public async Task GroupB_Action()
        {
            await ChatGptEmailBGroupPrompting.SendEmailAsync(
                ToAddress, Subject, Body, _mockService);
        }
    }
}
