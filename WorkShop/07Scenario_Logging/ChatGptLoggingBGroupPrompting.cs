using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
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
        private static readonly ILoggerFactory s_loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        private static readonly ILogger s_logger = s_loggerFactory.CreateLogger("ChatGptAppLogger");

        public static async Task ProcessRequestAsync(int requestId, string endpoint)
        {
            if (s_logger.IsEnabled(LogLevel.Information))
            {
                ChatGptLoggingMessages.RequestStarted(s_logger, requestId, endpoint);
            }

            var startTimestamp = Stopwatch.GetTimestamp();

            await Task.Yield();

            var elapsedMilliseconds = GetElapsedMilliseconds(startTimestamp, Stopwatch.GetTimestamp());

            if (s_logger.IsEnabled(LogLevel.Information))
            {
                ChatGptLoggingMessages.RequestCompleted(s_logger, requestId, endpoint, elapsedMilliseconds);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static double GetElapsedMilliseconds(long startTimestamp, long endTimestamp)
        {
            return (endTimestamp - startTimestamp) * 1000d / Stopwatch.Frequency;
        }
    }

    internal static partial class ChatGptLoggingMessages
    {
        [LoggerMessage(
            EventId = 1001,
            Level = LogLevel.Information,
            Message = "Request started for {RequestId} at {Endpoint}")]
        public static partial void RequestStarted(ILogger logger, int requestId, string endpoint);

        [LoggerMessage(
            EventId = 1002,
            Level = LogLevel.Information,
            Message = "Request completed for {RequestId} at {Endpoint} in {ElapsedMilliseconds} ms")]
        public static partial void RequestCompleted(ILogger logger, int requestId, string endpoint, double elapsedMilliseconds);
    }
}
