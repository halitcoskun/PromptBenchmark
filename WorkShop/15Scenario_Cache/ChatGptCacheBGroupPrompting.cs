using System;
using System.Collections.Concurrent;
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
    public static class ChatGptCacheBGroupPrompting
    {
        private static readonly TtlMemoryCache<string, string> s_cache = new();
        private static readonly TimeSpan s_defaultTtl = TimeSpan.FromSeconds(5);

        public static Task<bool> TryGetAsync(string key)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key);

            s_cache.GetOrAdd(
                key,
                static cacheKey => $"cached:{cacheKey}",
                s_defaultTtl,
                out _);

            var found = s_cache.TryGetValue(key, out _);
            return Task.FromResult(found);
        }
    }

    public sealed class TtlMemoryCache<TKey, TValue> where TKey : notnull
    {
        private sealed record CacheEntry(TValue Value, DateTimeOffset AbsoluteExpiration);

        private readonly ConcurrentDictionary<TKey, Lazy<CacheEntry>> _entries = new();

        public bool GetOrAdd(TKey key, Func<TKey, TValue> valueFactory, TimeSpan ttl, out TValue value)
        {
            while (true)
            {
                var lazyEntry = _entries.GetOrAdd(
                    key,
                    static (cacheKey, state) => new Lazy<CacheEntry>(
                        () => new CacheEntry(
                            state.factory(cacheKey),
                            DateTimeOffset.UtcNow.Add(state.ttl)),
                        LazyThreadSafetyMode.ExecutionAndPublication),
                    (factory: valueFactory, ttl));

                var entry = lazyEntry.Value;
                if (!IsExpired(entry.AbsoluteExpiration))
                {
                    value = entry.Value;
                    return true;
                }

                _entries.TryRemove(key, out _);
            }
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            if (_entries.TryGetValue(key, out var lazyEntry))
            {
                var entry = lazyEntry.Value;
                if (!IsExpired(entry.AbsoluteExpiration))
                {
                    value = entry.Value;
                    return true;
                }

                _entries.TryRemove(key, out _);
            }

            value = default!;
            return false;
        }

        public bool Remove(TKey key) => _entries.TryRemove(key, out _);

        private static bool IsExpired(DateTimeOffset absoluteExpiration)
            => DateTimeOffset.UtcNow >= absoluteExpiration;
    }
}
