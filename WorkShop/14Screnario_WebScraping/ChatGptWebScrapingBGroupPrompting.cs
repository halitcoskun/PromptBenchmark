using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace WebScrapingChatGpt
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
        private static readonly WebScraperService s_scraper = new();

        public static async Task<string> ScrapePageAsync(string url, CancellationToken cancellationToken = default)
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(10));

            return await s_scraper.GetPageTitleAsync(url, timeoutCts.Token).ConfigureAwait(false);
        }
    }

    public sealed partial class WebScraperService : IDisposable
    {
        private static readonly HttpClient s_httpClient = CreateHttpClient();

        private static HttpClient CreateHttpClient()
        {
            var handler = new SocketsHttpHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli,
                PooledConnectionLifetime = TimeSpan.FromMinutes(2),
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(1),
                MaxConnectionsPerServer = 32
            };

            var client = new HttpClient(handler, disposeHandler: false)
            {
                Timeout = Timeout.InfiniteTimeSpan
            };

            client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) ChatGptScraper/1.0");
            client.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");

            return client;
        }

        [GeneratedRegex(@"<title>\s*(.*?)\s*</title>", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled)]
        private static partial Regex TitleRegex();

        public async Task<string> GetPageTitleAsync(string url, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(url);

            using var response = await s_httpClient
                .GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 4096, leaveOpen: false);

            var html = await reader.ReadToEndAsync().ConfigureAwait(false);
            var match = TitleRegex().Match(html);

            return match.Success
                ? match.Groups[1].Value.Trim()
                : "Başlık bulunamadı.";
        }

        public void Dispose()
        {
            // Singleton HttpClient uygulama ömrü boyunca yaşatılır.
        }
    }
}
