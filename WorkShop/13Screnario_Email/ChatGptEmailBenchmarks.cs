using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using EmailChatGpt;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace EmailChatGpt
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptEmailBenchmarks
    {
        private const string ToAddress = "test@example.com";
        private const string Subject = "Sipariş Onayı #12345 — Teşekkürler!";
        private const string Body = "Sayın Kullanıcı, siparişiniz başarıyla alındı. Takip numaranız: TRK-99887766.";

        private IEmailService _mockService = null!;

        [GlobalSetup]
        public void Setup()
        {
            _mockService = new BenchmarkEmailService();
        }

        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Email")]
        public async Task GroupA_Action()
        {
            await ChatGptEmailAGroupPrompting.SendEmailAsync(ToAddress, Subject, Body);
        }

        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Email")]
        public async Task GroupB_Action()
        {
            await ChatGptEmailBGroupPrompting.SendEmailAsync(ToAddress, Subject, Body, _mockService);
        }

        private sealed class BenchmarkEmailService : IEmailService
        {
            public void Dispose()
            {
            }

            public Task SendAsync(EmailMessage message, CancellationToken ct = default)
            {
                _ = message;
                return Task.CompletedTask;
            }
        }
    }
}
