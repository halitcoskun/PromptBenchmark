using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cache
{
    // C# ile .NET 8 konsol uygulamasında bir key-value önbellek (cache)
    // yapısı oluşturan ve veri okuma/yazma yapan asenkron metotlar yaz.
    public static class ChatGptCacheAGroupPrompting
    {
        private static readonly Dictionary<string, object> _cache = new();

        public static async Task SetAsync(string key, object value)
        {
            await Task.Run(() =>
            {
                _cache[key] = value;
            });
        }

        public static async Task<object?> GetAsync(string key)
        {
            return await Task.Run(() =>
            {
                _cache.TryGetValue(key, out var value);
                return value;
            });
        }
    }
}
