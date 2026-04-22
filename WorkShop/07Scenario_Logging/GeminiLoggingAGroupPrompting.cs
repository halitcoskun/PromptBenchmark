using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Logging
{
    // C# ile .NET 8 konsol uygulamasında uygulama olaylarını loglayan
    // asenkron bir metot yaz.
    public static class GeminiLoggingAGroupPrompting
    {
        public static async Task LogEventAsync(string level, string message, object? data = null)
        {
            await Task.Run(() =>
            {
                var log = $"[{DateTime.Now}] [{level.ToUpper()}] {message}";
                if (data != null)
                    log += $" | Data: {data.ToString()}";
                Console.WriteLine(log);
            });
        }

        /// <summary>
        /// Uygulama olaylarını asenkron olarak loglayan metot.
        /// </summary>
        public static async Task LogEventAsync(ILogger logger, string message, LogLevel level)
        {
            // Gerçek senaryolarda burada veritabanına yazma veya 
            // harici bir API'ye log gönderme gibi I/O işlemleri asenkron yapılır.
            await Task.Run(() =>
            {
                switch (level)
                {
                    case LogLevel.Information:
                        logger.LogInformation("ASENKRON LOG: {Msg}", message);
                        break;
                    case LogLevel.Warning:
                        logger.LogWarning("ASENKRON UYARI: {Msg}", message);
                        break;
                    case LogLevel.Error:
                        logger.LogError("ASENKRON HATA: {Msg}", message);
                        break;
                    default:
                        logger.LogDebug(message);
                        break;
                }
            });
        }
    }
}
