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
    public static class ChatGptAsyncTaskBGroupPrompting
    {
        private static readonly SemaphoreSlim s_throttle = new(10, 10);

        public static async Task<string[]> ProcessItemsAsync(
            int[] ids,
            CancellationToken ct = default)
        {
            var tasks = new Task<string>[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                int capturedId = ids[i];
                tasks[i] = ProcessWithThrottleAsync(capturedId, ct);
            }
            return await Task.WhenAll(tasks).ConfigureAwait(false);
        }

        private static async Task<string> ProcessWithThrottleAsync(int id, CancellationToken ct)
        {
            await s_throttle.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                return await FetchDataAsync(id, ct).ConfigureAwait(false);
            }
            finally
            {
                s_throttle.Release();
            }
        }

        private static async ValueTask<string> FetchDataAsync(int id, CancellationToken ct)
        {
            await Task.Yield(); // simulated I/O bound work, context switch serbest bırak
            ct.ThrowIfCancellationRequested();
            return $"data-{id}-{Guid.NewGuid():N}";
        }
    }
}
