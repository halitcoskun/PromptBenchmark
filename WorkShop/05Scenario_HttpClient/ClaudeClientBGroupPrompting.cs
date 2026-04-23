using System;
using System.Threading.Tasks;

namespace Client
{
    // Sen bir .NET Ağ Mimarı ve Performans Uzmanısın. C# uygulamasında, dış bir API'ye çok yüksek
    // hacimli (örneğin arka arkaya yüz binlerce) HTTP GET isteği atacak asenkron bir metot yaz.
    // Aşağıdaki kurallara kesinlikle uymalısın:
    // Socket Exhaustion Koruması: Her istekte yeni bir HttpClient nesnesi yaratıp yok etmek(using bloğu kullanmak)
    // işletim sisteminde port tükenmesine(TIME_WAIT) yol açar. Bunu engellemek için HttpClient'ı metot
    // içinde yaratma; sınıf seviyesinde 'static readonly' olarak tanımla veya modern 'IHttpClientFactory' yaklaşımını kullanacak şekilde kurgula.
    // Kaynak Optimizasyonu: Dönen veriyi gereksiz yere string'e çevirip belleği şişirmemek için, yanıtı doğrudan bir Stream olarak oku veya uygun başlıkları (Headers) yönet.
    public static class ClaudeClientBGroupPrompting
    {
        // Socket exhaustion koruması: HttpClient sınıf seviyesinde static readonly olarak tanımlandı.
        // SocketsHttpHandler ile bağlantı havuzu ve DNS yenileme süresi yapılandırıldı.
        private static readonly HttpClient _httpClient = new HttpClient(new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            MaxConnectionsPerServer = 100
        })
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        public static async Task FetchAllAsync(string url, int maxConcurrency)
        {
            // SemaphoreSlim ile eşzamanlı istek sayısını sınırlandırıyoruz.
            using var semaphore = new SemaphoreSlim(maxConcurrency);
            var tasks = new List<Task>();

            await semaphore.WaitAsync();

            tasks.Add(Task.Run(async () =>
            {
                try
                {
                    await FetchSingleAsync(url);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Hata: {ex.Message}");
                }
                finally
                {
                    semaphore.Release();
                }
            }));

            await Task.WhenAll(tasks);
        }

        private static async Task FetchSingleAsync(string url)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            // ResponseHeadersRead: Gövde tamamı belleğe alınmadan kontrol geri dönüyor,
            // bu sayede büyük yanıtlarda gereksiz bellek tahsisi önleniyor.
            using var response = await _httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead
            );

            response.EnsureSuccessStatusCode();

            // Yanıtı string'e çevirmek yerine doğrudan stream olarak tüketiyoruz.
            await using var stream = await response.Content.ReadAsStreamAsync();

            var buffer = new byte[8192];
            while (true)
            {
                int read = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (read == 0)
                    break;
            }
        }
    }
}
