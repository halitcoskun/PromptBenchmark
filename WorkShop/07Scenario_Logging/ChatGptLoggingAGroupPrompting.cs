using System;
using System.Threading.Tasks;

namespace Logging
{
    // C# ile .NET 8 konsol uygulamasında uygulama olaylarını loglayan
    // asenkron bir metot yaz.
    public static class ChatGptLoggingAGroupPrompting
    {
        public static async Task LogEventAsync(string level, string message, object? data = null)
        {
            var timestamp = DateTime.UtcNow;
            await Task.Run(() =>
            {
                var logLine = $"[{timestamp:O}] [{level.ToUpperInvariant()}] {message}";
                if (data is not null)
                {
                    logLine += $" | Data: {data}";
                }

                Console.WriteLine(logLine);
            }).ConfigureAwait(false);
        }

        public static async Task ProcessRequestAsync(int requestId, string endpoint)
        {
            await LogEventAsync("info", $"Request started: {endpoint}", new { requestId, endpoint }).ConfigureAwait(false);

            await Task.Yield();

            await LogEventAsync("info", $"Request completed: {endpoint}", new { requestId, duration = "5ms" }).ConfigureAwait(false);
        }
    }
}
