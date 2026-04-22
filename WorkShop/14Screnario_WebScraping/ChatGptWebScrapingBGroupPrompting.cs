using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace WebScraping
{
    // Sen bir .NET HTTP ve Web Scraping Uzmanı ve Kıdemli Backend Mimarısın.
    // .NET 8 konsol uygulaması için üretim ortamına hazır, kaynak sızıntısı olmayan,
    // yeniden kullanılabilir (pooled) HttpClient tabanlı web scraping servisi yaz.
    // Aşağıdaki kurallara kesinlikle uymalısın:
    // HttpClient Yönetimi: Her istekte new HttpClient() oluşturma; socket exhaustion'a
    // yol açar. Bunun yerine statik singleton HttpClient kullan. SocketsHttpHandler ile
    // connection pool parametrelerini yapılandır (PooledConnectionLifetime = 2 dakika).
    // Timeout & Cancellation: Her isteğe CancellationToken ve Timeout ata; askıda kalan
    // bağlantıların thread pool'u tüketmesini önle.
    // ReadAsStreamAsync: İçeriği GetStringAsync ile tek seferde string'e çevirme;
    // ReadAsStreamAsync + StreamReader ile streaming oku, büyük sayfalarda bellek baskısını azalt.
    // HTML Parsing: string.IndexOf + Substring yerine Regex.IsMatch ile derlenmiş
    // (compiled, statik) regex kullan; tekrarlı çağrılarda regex recompile maliyeti sıfırla.
    // Header Yönetimi: User-Agent ve Accept header'larını her istekte set etme;
    // singleton client üzerinde DefaultRequestHeaders ile bir kez ayarla.
    public static class ChatGptWebScrapingBGroupPrompting
    {
        // Singleton HttpClient — SocketsHttpHandler ile connection pool kontrolü
        private static readonly HttpClient s_client = BuildClient();

        // Statik compiled regex — her çağrıda recompile yok
        private static readonly Regex s_titleRegex = new(
            @"<title[^>]*>\s*(?<title>[^<]*)\s*</title>",
            RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant,
            matchTimeout: TimeSpan.FromSeconds(5));

        private static HttpClient BuildClient()
        {
            var handler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(2),
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(1),
                MaxConnectionsPerServer = 10,
                EnableMultipleHttp2Connections = true,
            };
            var client = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(15),
            };
            // Header'lar bir kez set edilir — her istekte allocation yok
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mozilla/5.0 (compatible; BenchmarkBot/1.0)");
            client.DefaultRequestHeaders.Accept.ParseAdd("text/html");
            return client;
        }

        public static async Task<string> ScrapePageAsync(
            string url,
            CancellationToken ct = default)
        {
            using var response = await s_client
                .GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct)
                .ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            // Stream üzerinden oku — büyük HTML'de tek string allocation yerine akış
            await using var stream = await response.Content
                .ReadAsStreamAsync(ct)
                .ConfigureAwait(false);

            using var reader = new System.IO.StreamReader(stream);
            return await reader.ReadToEndAsync(ct).ConfigureAwait(false);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static async Task<string> ExtractTitleAsync(string html)
        {
            return await Task.Run(() =>
            {
                var match = s_titleRegex.Match(html);
                return match.Success ? match.Groups["title"].Value.Trim() : string.Empty;
            }).ConfigureAwait(false);
        }
    }
}
