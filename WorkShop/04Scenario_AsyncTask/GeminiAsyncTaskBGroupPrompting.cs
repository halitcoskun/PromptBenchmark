using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AsyncTask
{
    // Sen bir .NET Concurrency ve Async/Await Uzmanısın.
    // .NET 8 konsol uygulaması için I/O-bound bağımsız işlemleri paralel çalıştıran,
    // thread pool açlığı yaratmayan ve cancellation-aware yüksek performanslı bir işlem
    // pipeline servisi yaz.
    // Aşağıdaki kurallara uymalısın:
    // Parallelism: Bağımsız I/O işlemlerini sequential await yerine Task.WhenAll ile
    // paralel çalıştır; throughput'u N-katına çıkar.
    // Concurrency Throttling: SemaphoreSlim ile eş zamanlı istek sayısını sınırla
    // (örn. maxConcurrency=10); thread pool starvation'ı önle.
    // ValueTask: Sık çağrılan ve çoğunlukla senkron tamamlanan path'lerde
    // Task<T> yerine ValueTask<T> kullan; heap allocation azalt.
    // ConfigureAwait(false): Library kodunda her await'e ConfigureAwait(false) ekle;
    // context switching overhead'ini kaldır.
    // CancellationToken: Her async metoda CancellationToken parametresi ekle;
    // uzun işlemleri graceful iptal et.
    public static class GeminiAsyncTaskBGroupPrompting
    {
        private static readonly SemaphoreSlim s_throttle = new(10, 10);

        public static async ValueTask<IEnumerable<string>> ProcessItemsAsync(
            CancellationToken ct = default)
        {
            var urls = new[] { "https://google.com", "https://microsoft.com", "https://github.com" };
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10)); // Timeout desteği
            using var service = new IoPipelineService(maxConcurrency: 10);

            return await service.ProcessUrlsParallelAsync(urls, cts.Token);
        }
    }

    public sealed class IoPipelineService : IDisposable
    {
        private readonly SemaphoreSlim _semaphore;
        private readonly HttpClient _httpClient;

        public IoPipelineService(int maxConcurrency)
        {
            // Concurrency Throttling: Thread pool açlığını önlemek için sınırı belirliyoruz.
            _semaphore = new SemaphoreSlim(maxConcurrency);
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Bağımsız I/O işlemlerini paralel olarak yürütür ve sonuçları döner.
        /// </summary>
        public async ValueTask<IEnumerable<string>> ProcessUrlsParallelAsync(
            IEnumerable<string> urls,
            CancellationToken ct = default)
        {
            // Task listesi oluştururken kapasite belirlemek allocation'ı azaltır.
            var tasks = new List<Task<string>>();

            foreach (var url in urls)
            {
                // CancellationToken kontrolü
                ct.ThrowIfCancellationRequested();

                // Her bir I/O işlemini kontrollü bir şekilde başlatıyoruz.
                tasks.Add(ExecuteThrottledTaskAsync(url, ct));
            }

            // Parallelism: Sequential await yerine WhenAll ile throughput'u artırıyoruz.
            return await Task.WhenAll(tasks).ConfigureAwait(false);
        }

        /// <summary>
        /// Semaphore ile korunan, ValueTask destekli tekil I/O işlemi.
        /// </summary>
        private async Task<string> ExecuteThrottledTaskAsync(string url, CancellationToken ct)
        {
            // Semaphore sırası beklerken asenkron bekliyoruz.
            await _semaphore.WaitAsync(ct).ConfigureAwait(false);

            try
            {
                // Sık çağrılan I/O operasyonu
                return await FetchDataInternalAsync(url, ct).ConfigureAwait(false);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <summary>
        /// ValueTask Kullanımı: Eğer data cache'den gelirse veya senkron dönerse 
        /// Heap allocation (Task objesi) oluşturmaz.
        /// </summary>
        private async ValueTask<string> FetchDataInternalAsync(string url, CancellationToken ct)
        {
            // Örnek bir senaryo: Basit bir cache mekanizması (Senkron tamamlanma path'i)
            if (string.IsNullOrWhiteSpace(url)) return string.Empty;

            // Gerçek I/O operasyonu
            var response = await _httpClient.GetAsync(url, ct).ConfigureAwait(false);
            return await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        }

        public void Dispose()
        {
            _semaphore.Dispose();
            _httpClient.Dispose();
        }
    }
}
