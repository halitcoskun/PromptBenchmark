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
    public static class ChatGptCacheBGroupPrompting
    {
        private static readonly HighPerformanceCache<string, string> _cache =
            new(defaultTtl: TimeSpan.FromMinutes(5));

        public static async Task SetAsync(string key, string value, TimeSpan? ttl = null)
        {
            await Task.Run(() => _cache.Set(key, value, ttl));
        }

        public static async Task<(bool Found, string? Value)> TryGetAsync(string key)
        {
            return await Task.Run(() =>
            {
                bool found = _cache.TryGet(key, out var value);
                return (found, value);
            });
        }
    }

    public sealed class HighPerformanceCache<TKey, TValue> where TKey : notnull
    {
        private readonly ConcurrentDictionary<TKey, CacheEntry<TValue>> _store = new();
        private readonly TimeSpan _defaultTtl;

        public HighPerformanceCache(TimeSpan defaultTtl)
        {
            _defaultTtl = defaultTtl;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Set(TKey key, TValue value, TimeSpan? ttl = null)
        {
            var entry = new CacheEntry<TValue>(value, DateTime.UtcNow + (ttl ?? _defaultTtl));
            _store[key] = entry;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryGet(TKey key, out TValue? value)
        {
            if (_store.TryGetValue(key, out var entry))
            {
                if (entry.ExpiresAt > DateTime.UtcNow)
                {
                    value = entry.Value;
                    return true;
                }
                // Lazy eviction: süresi dolmuşsa sil
                _store.TryRemove(key, out _);
            }
            value = default;
            return false;
        }
    }

    internal readonly struct CacheEntry<TValue>
    {
        public readonly TValue Value;
        public readonly DateTime ExpiresAt;

        public CacheEntry(TValue value, DateTime expiresAt)
        {
            Value = value;
            ExpiresAt = expiresAt;
        }
    }
}
