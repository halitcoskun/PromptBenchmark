using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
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
    public static class GeminiLoggingBGroupPrompting
    {
        private static Guid _testGuid = Guid.NewGuid();
        private const string _testRoute = "/api/v1/resource";
        public static void ProcessRequest(ProcessingService optimizedService)
        {
            optimizedService.Process(_testGuid, _testRoute);
        }
    }

    // 1. Log Tanımları: LoggerMessage Source Generator kullanımı
    public static partial class LogDefinitions
    {
        // Statik field delegateleri Source Generator tarafından compile-time'da üretilir.
        [LoggerMessage(
            EventId = 1001,
            Level = LogLevel.Information,
            Message = "Processed request {RequestId} for {Endpoint} in {ElapsedMs}ms")]
        public static partial void LogRequestCompleted(
            this ILogger logger,
            Guid requestId,
            string endpoint,
            double elapsedMs);

        [LoggerMessage(
            EventId = 5001,
            Level = LogLevel.Error,
            Message = "Critical failure during {Operation}")]
        public static partial void LogCriticalError(
            this ILogger logger,
            string operation,
            Exception ex);
    }

    // 2. İş Mantığı Servisi
    public class ProcessingService
    {
        private readonly ILogger _logger;

        public ProcessingService(ILogger logger)
        {
            _logger = logger;
        }

        public void Process(Guid reqId, string route)
        {
            // High-performance timestamping (GC-Free)
            long start = Stopwatch.GetTimestamp();

            try
            {
                DoWork();
            }
            finally
            {
                // IsEnabled Guard: Log seviyesi kapalıysa hesaplama ve çağrı yapılmaz.
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    // .NET 7+ ile gelen zero-alloc elapsed zaman hesaplama
                    double elapsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                    _logger.LogRequestCompleted(reqId, route, elapsedMs);
                }
            }
        }

        private void DoWork() => Thread.SpinWait(500); // Gerçek yük simülasyonu
    }
}
