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
            await Task.Run(() =>
            {
                var log = $"[{DateTime.Now}] [{level.ToUpper()}] {message}";
                if (data != null)
                    log += $" | Data: {data.ToString()}";
                Console.WriteLine(log);
            });
        }

        public static async Task ProcessRequestAsync(int requestId, string endpoint)
        {
            await LogEventAsync("info", $"Request started: {endpoint}", new { requestId, endpoint });
            await Task.Delay(0); // simulated work
            await LogEventAsync("info", $"Request completed: {endpoint}", new { requestId, duration = "5ms" });
        }
    }
}
