using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Cache
{
    // Sen bir .NET Distributed Systems Mimarı ve Concurrency Uzmanısın.
    // .NET 8 konsol uygulaması için thread-safe, yüksek-concurrency ortamında
    // race condition olmayan, TTL (Time-To-Live) destekli in-memory cache servisi yaz.
    // Aşağıdaki kurallara uymalısın:
    // Thread Safety: Dictionary yerine ConcurrentDictionary kullan; lock() bloğu ekleme,
    // lock-free GetOrAdd/TryGetValue API'larıyla çalış.
    // TTL Expiration: Her cache entry'sine AbsoluteExpiration bilgisi ekle;
    // Get sırasında süresi dolmuş entry'leri lazy eviction ile temizle.
    // Generic API: object yerine TValue generic tip kullan; boxing/unboxing allocation'ından kaç.
    // Null Safety: TryGet pattern (out parametresi) ile null dönüşten kaç; bool başarı kodu dön.
    // Atomicity: Aynı key için eş zamanlı çoklu write'larda GetOrAdd'in factory delegate'ini
    // sadece bir kez çalıştır (Lazy<T> pattern).
    public static class GeminiCacheBGroupPrompting
    {
        public static async Task TryGetAsync(string key)
        {
            await Task.Run(() =>
            {
                var cache = new PerformanceCache<string, string>();

                // 5 saniye ömürlü veri ekle
                cache.GetOrAdd("key1", k => "Çok pahalı hesaplanan veri", TimeSpan.FromSeconds(5), out var val);

                if (cache.TryGet("key1", out var cachedVal))
                {

                }
            });
        }
    }
    public class PerformanceCache<TKey, TValue> where TKey : notnull
    {
        // Cache entry'sini ve expiration mantığını kapsülleyen iç yapı
        private record CacheItem(TValue Value, DateTime Expiry);

        // Lazy<T> kullanımı, factory delegate'in birden fazla thread tarafından 
        // aynı anda tetiklenmesini (Race Condition) engeller.
        private readonly ConcurrentDictionary<TKey, Lazy<CacheItem>> _cache = new();

        /// <summary>
        /// Cache'e veri ekler veya mevcut veriyi döner. 
        /// Factory delegate sadece gerekliyse ve bir kez çalışır.
        /// </summary>
        public bool GetOrAdd(TKey key, Func<TKey, TValue> valueFactory, TimeSpan ttl, out TValue value)
        {
            var lazyItem = _cache.GetOrAdd(key, k => new Lazy<CacheItem>(() =>
            {
                var createdValue = valueFactory(k);
                return new CacheItem(createdValue, DateTime.UtcNow.Add(ttl));
            }, LazyThreadSafetyMode.ExecutionAndPublication));

            var item = lazyItem.Value;

            // Lazy Eviction: Eğer süresi dolmuşsa sil ve tekrar dene (Recursion veya TryAdd mantığı)
            if (DateTime.UtcNow > item.Expiry)
            {
                _cache.TryRemove(key, out _);
                return GetOrAdd(key, valueFactory, ttl, out value); // Yeniden üretme süreci
            }

            value = item.Value;
            return true;
        }

        /// <summary>
        /// Key mevcutsa ve süresi dolmamışsa değeri döner.
        /// </summary>
        public bool TryGet(TKey key, out TValue value)
        {
            value = default!;

            if (_cache.TryGetValue(key, out var lazyItem))
            {
                var item = lazyItem.Value;

                if (DateTime.UtcNow <= item.Expiry)
                {
                    value = item.Value;
                    return true;
                }

                // Süresi dolmuşsa (Lazy Eviction)
                _cache.TryRemove(key, out _);
            }

            return false;
        }

        /// <summary>
        /// Cache temizleme.
        /// </summary>
        public void Remove(TKey key) => _cache.TryRemove(key, out _);
    }
}
