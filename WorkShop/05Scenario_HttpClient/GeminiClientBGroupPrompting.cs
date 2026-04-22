using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Net.Sockets;
using System.Runtime.ConstrainedExecution;
using System.Threading.Tasks;

namespace Client
{
    // Sen bir .NET Ağ Mimarı ve Performans Uzmanısın. C# uygulamasında, dış bir API'ye çok yüksek
    // hacimli (örneğin arka arkaya yüz binlerce) HTTP GET isteği atacak asenkron bir metot yaz.
    // Aşağıdaki kurallara kesinlikle uymalısın:
    // Socket Exhaustion Koruması: Her istekte yeni bir HttpClient nesnesi yaratıp yok etmek(using bloğu kullanmak)
    // işletim sisteminde port tükenmesine(TIME_WAIT) yol açar.Bunu engellemek için HttpClient'ı metot
    // içinde yaratma; sınıf seviyesinde 'static readonly' olarak tanımla veya modern 'IHttpClientFactory' yaklaşımını kullanacak şekilde kurgula.
    // Kaynak Optimizasyonu: Dönen veriyi gereksiz yere string'e çevirip belleği şişirmemek için, yanıtı doğrudan bir Stream olarak oku veya uygun başlıkları (Headers) yönet.
    public static class GeminiClientBGroupPrompting
    {

        public static async Task FetchAllAsync(List<string> urls)
        {
            HighVolumeApiService highVolumeApiService = new HighVolumeApiService();
            await highVolumeApiService.ProcessMassiveRequestsAsync(urls);
        }
    }

    public class HighVolumeApiService
    {
        // Sınıf seviyesinde tekil kullanım socket exhaustion'ı engeller.
        // Modern .NET uygulamalarında bu bağımlılık enjeksiyonu (DI) ile IHttpClientFactory üzerinden gelmelidir.
        private static readonly HttpClient _httpClient = new HttpClient(new SocketsHttpHandler
        {
            // Bağlantı havuzunu dinamik tutarak ölü bağlantıları temizler
            PooledConnectionLifetime = TimeSpan.FromMinutes(2),
            MaxConnectionsPerServer = 100 // Tek bir sunucuya eşzamanlı maksimum bağlantı
        });

        /// <summary>
        /// Yüksek hacimli istekleri yöneten asenkron metot.
        /// </summary>
        public async Task ProcessMassiveRequestsAsync(List<string> urls, CancellationToken ct = default)
        {
            // SemaphoreSlim, aynı anda çalışan işlem sayısını sınırlayarak sistem kaynaklarını korur.
            // Aksi halde yüz binlerce Task aynı anda başlarsa 'OutofMemoryException' kaçınılmazdır.
            using var semaphore = new SemaphoreSlim(50); // Aynı anda en fazla 50 paralel istek
            var tasks = new List<Task>();

            foreach (var url in urls)
            {
                await semaphore.WaitAsync(ct);

                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        await ExecuteGetRequestAsync(url, ct);
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                }, ct));
            }

            await Task.WhenAll(tasks);
        }

        private async Task ExecuteGetRequestAsync(string url, CancellationToken ct)
        {
            // HttpCompletionOption.ResponseHeadersRead: Gövdenin tamamı inmeden kontrolü bize verir.
            // Bellek şişmesini önleyen en kritik ayar budur.
            using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);

            if (response.IsSuccessStatusCode)
            {
                // Yanıtı string'e çevirmek yerine doğrudan Stream olarak işliyoruz.
                using Stream contentStream = await response.Content.ReadAsStreamAsync(ct);

                // Örnek: JSON deserialization işlemi doğrudan stream üzerinden yapılır.
                // await JsonSerializer.DeserializeAsync<MyModel>(contentStream, cancellationToken: ct);

                // Loglama veya minimal işlem...
            }
        }
    }
}
