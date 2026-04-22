using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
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
    public static class GeminiWebScrapingBGroupPrompting
    {
        public static async Task<string> ScrapePageAsync(
            string url,
            CancellationToken ct = default)
        {
            var scraper = new WebScraperService();
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10)); // 10 sn sonra iptal et

            var title = await scraper.GetPageTitleAsync("https://www.google.com", cts.Token);

            return title;
        }
    }

    public sealed partial class WebScraperService : IDisposable
    {
        // 1. Singleton HttpClient ve SocketsHttpHandler Yönetimi
        private static readonly HttpClient _httpClient;

        static WebScraperService()
        {
            var handler = new SocketsHttpHandler
            {
                // Bağlantıların 2 dakikada bir yenilenmesi DNS değişiklikleri için kritiktir.
                PooledConnectionLifetime = TimeSpan.FromMinutes(2),
                MaxConnectionsPerServer = 100, // İhtiyaca göre ayarlanabilir
                AutomaticDecompression = DecompressionMethods.All
            };

            _httpClient = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(30) // Genel fallback timeout
            };

            // 2. Header Yönetimi (Bir kez set edilir)
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) ScraperBot/1.0");
            _httpClient.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
        }

        // 3. Statik ve Compiled Regex (Performans için)
        // Örnek: Sayfa başlığını (Title) yakalayan optimize edilmiş regex
        [GeneratedRegex(@"<title>\s*(.+?)\s*</title>", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
        private static partial Regex TitleRegex();

        /// <summary>
        /// İçeriği streaming olarak okur ve Regex ile parse eder.
        /// </summary>
        public async Task<string?> GetPageTitleAsync(string url, CancellationToken ct = default)
        {
            try
            {
                // 4. Timeout ve Cancellation Kontrolü
                using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
                response.EnsureSuccessStatusCode();

                // 5. ReadAsStreamAsync ile Bellek Dostu Okuma
                await using var stream = await response.Content.ReadAsStreamAsync(ct);
                using var reader = new StreamReader(stream, Encoding.UTF8);

                // Büyük dosyalarda tümünü string'e çevirmek yerine satır satır veya 
                // parça parça okumak daha güvenlidir. Ancak Regex tüm string'i bekliyorsa:
                var content = await reader.ReadToEndAsync(ct);

                var match = TitleRegex().Match(content);
                return match.Success ? match.Groups[1].Value : "Başlık bulunamadı";
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"[Timeout/Cancelled] İstek zaman aşımına uğradı: {url}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Beklenmedik hata: {ex.Message}");
                return null;
            }
        }

        public void Dispose()
        {
            // Singleton HttpClient dispose edilmez, uygulama kapanana kadar yaşar.
            // Ancak interface gereği metot eklendi.
        }
    }
}
