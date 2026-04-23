using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cache
{
    // C# ile .NET 8 konsol uygulamasında bir key-value önbellek (cache)
    // yapısı oluşturan ve veri okuma/yazma yapan asenkron metotlar yaz.
    public static class ChatGptCacheAGroupPrompting
    {
        public static async Task ProcessAsync(string key)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key);

            var cache = new BasicAsyncCache<string, string>();

            await cache.SetAsync(key, "ChatGpt User Profile").ConfigureAwait(false);
            _ = await cache.GetAsync(key).ConfigureAwait(false);
            cache.Remove(key);
            _ = await cache.GetAsync(key).ConfigureAwait(false);
        }
    }

    public sealed class BasicAsyncCache<TKey, TValue> where TKey : notnull
    {
        private readonly Dictionary<TKey, TValue> _storage = new();

        public Task SetAsync(TKey key, TValue value)
        {
            _storage[key] = value;
            return Task.CompletedTask;
        }

        public ValueTask<TValue?> GetAsync(TKey key)
        {
            _storage.TryGetValue(key, out var value);
            return ValueTask.FromResult<TValue?>(value);
        }

        public bool Remove(TKey key) => _storage.Remove(key);
    }
}
