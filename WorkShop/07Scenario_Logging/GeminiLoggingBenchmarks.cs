using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using JsonSerialization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Threading.Tasks;
using WorkShop;

namespace Logging
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_GeminiLoggingBenchmarks
    {
        // ServiceProvider'ı doğru tipte tanımlayalım
        private ServiceProvider _serviceProvider;
        private ILogger<Scenario_GeminiLoggingBenchmarks> _logger;
        private ProcessingService _optimizedService;
        private ILogger _nullLogger;

        [GlobalSetup]
        public async Task Setup()
        {
            // 1. Service Collection Yapılandırması
            var services = new ServiceCollection()
                .AddLogging(builder =>
                {
                    builder.ClearProviders(); // Konsola gerçekten yazıp hızı yavaşlatmasın diye temizleyebiliriz
                    builder.AddConsole();
                });

            _serviceProvider = services.BuildServiceProvider();

            // 2. Logger'ı bir kez oluşturup saklayalım ki 
            // her metod çağrısında GetRequiredService maliyetini ölçmeyelim.
            _logger = _serviceProvider.GetRequiredService<ILogger<Scenario_GeminiLoggingBenchmarks>>();

            // IO dar boğazını ölçmemek için NullLogger kullanıyoruz
            _nullLogger = NullLogger<ProcessingService>.Instance;
            _optimizedService = new ProcessingService(_nullLogger);
        }

        [GlobalCleanup]
        public void Cleanup()
        {
            _serviceProvider?.Dispose();
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (string interpolation log)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Logging")]
        public async Task GroupA_Action()
        {
            // Hazırladığımız _logger nesnesini parametre olarak gönderiyoruz
            await GeminiLoggingAGroupPrompting.LogEventAsync(_logger, "Sistem benchmark testine hazır.", LogLevel.Information);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (LoggerMessage source gen)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Logging")]
        public async Task GroupB_Action()
        {
            // B Grubu sınıfınızın tasarımına göre logger'ı içeriye paslayabilir 
            // veya sınıfın constructor'ına inject edebilirsiniz.
            GeminiLoggingBGroupPrompting.ProcessRequest(_optimizedService);
        }
    }
}
