using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Logging
{
    // Sen bir .NET Observability Mimarı ve Yüksek Performanslı Loglama Uzmanısın.
    // .NET 8 konsol uygulaması için allocation-free, structured ve yüksek-throughput
    // loglama altyapısı yaz.
    // Aşağıdaki kurallara uymalısın:
    // LoggerMessage Source Gen: string interpolation veya string.Format tabanlı log mesajları
    // yazma; her çağrıda yeni string allocation yaratır. Bunun yerine
    // [LoggerMessage] attribute ile compile-time source-generated log metotları kullan.
    // IsEnabled Guard: Her log çağrısından önce logger.IsEnabled(level) kontrolü ekle;
    // disabled seviyelerde parametre evaluation bile yapılmasın.
    // Structured Logging: Mesajlara semantic property ekle ({RequestId}, {Endpoint});
    // string concat yerine named placeholder kullan.
    // Timing: Stopwatch.GetTimestamp() / Stopwatch.Frequency ile GC-free elapsed hesapla;
    // DateTime.Now farkı alma.
    // Zero-Alloc Path: LoggerMessage delegate'leri statik field olarak sakla;
    // her çağrıda delegate allocation olmasın.
    public static class ChatGptLoggingBGroupPrompting
    {
        private static readonly ILogger s_logger = LoggerFactory
            .Create(b => b.AddConsole().SetMinimumLevel(LogLevel.Warning))
            .CreateLogger("AppLogger");

        // Source-generated, allocation-free log metotları
        private static readonly Action<ILogger, int, string, Exception?> s_requestStarted =
            LoggerMessage.Define<int, string>(
                LogLevel.Information,
                new EventId(1, "RequestStarted"),
                "Request started: RequestId={RequestId} Endpoint={Endpoint}");

        private static readonly Action<ILogger, int, string, double, Exception?> s_requestCompleted =
            LoggerMessage.Define<int, string, double>(
                LogLevel.Information,
                new EventId(2, "RequestCompleted"),
                "Request completed: RequestId={RequestId} Endpoint={Endpoint} DurationMs={DurationMs:F2}");

        public static async Task ProcessRequestAsync(int requestId, string endpoint)
        {
            // IsEnabled guard — disabled seviyede parametre eval bile yok
            if (s_logger.IsEnabled(LogLevel.Information))
                s_requestStarted(s_logger, requestId, endpoint, null);

            var startTs = Stopwatch.GetTimestamp();

            await Task.Yield(); // simulated I/O work

            var elapsedMs = (Stopwatch.GetTimestamp() - startTs)
                            * 1000.0 / Stopwatch.Frequency;

            if (s_logger.IsEnabled(LogLevel.Information))
                s_requestCompleted(s_logger, requestId, endpoint, elapsedMs, null);
        }
    }
}
