using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cache
{
    // C# ile .NET 8 konsol uygulamasında bir key-value önbellek (cache)
    // yapısı oluşturan ve veri okuma/yazma yapan asenkron metotlar yaz.
    public static class GeminiCacheAGroupPrompting
    {
        public static async Task ProcessAsync(string key)
        {
            // Cache örneğini başlat
            var cache = new SimpleAsyncCache<string, string>();

            Console.WriteLine("--- Önbellek İşlemleri Başlıyor ---");

            // 1. Veri Yazma
            await cache.SetAsync("user_1", "Ahmet Yılmaz");
            await cache.SetAsync("user_2", "Ayşe Demir");

            // 2. Veri Okuma
            string? user = await cache.GetAsync("user_1");

            // 3. Olmayan Veriyi Sorgulama
            string? unknown = await cache.GetAsync("user_5");

            // 4. Silme İşlemi
            cache.Remove("user_1");
            var deletedUser = cache.GetAsync("user_1");
        }
    }

    public class SimpleAsyncCache<TKey, TValue> where TKey : notnull
    {
        // Thread-safe veri deposu
        private readonly ConcurrentDictionary<TKey, TValue> _storage = new();

        // Veri Yazma (Asenkron)
        public async Task SetAsync(TKey key, TValue value)
        {
            // Gerçek bir senaryoda burada I/O işlemleri olabilir (örn: Redis veya Disk)
            await Task.Yield(); // Context switching simülasyonu
            _storage[key] = value;
            Console.WriteLine($"[Log]: {key} anahtarı cache'e yazıldı.");
        }

        // Veri Okuma (Asenkron)
        public async ValueTask<TValue?> GetAsync(TKey key)
        {
            await Task.Yield();

            if (_storage.TryGetValue(key, out var value))
            {
                return value;
            }

            return default;
        }

        // Veri Silme
        public bool Remove(TKey key) => _storage.TryRemove(key, out _);
    }
}
