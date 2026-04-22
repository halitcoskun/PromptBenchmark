using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AsyncTask
{
    // C# ile .NET 8 konsol uygulamasında birden fazla asenkron işlemi
    // sırayla çalıştırıp sonuçlarını listede toplayan bir metot yaz.
    public static class ChatGptAsyncTaskAGroupPrompting
    {
        public static async Task<List<string>> ProcessItemsAsync(int[] ids)
        {
            var results = new List<string>();
            foreach (var id in ids)
            {
                var result = await FetchDataAsync(id);
                results.Add(result);
            }
            return results;
        }

        private static async Task<string> FetchDataAsync(int id)
        {
            await Task.Delay(0); // simulated async work
            return $"data-{id}-{Guid.NewGuid():N}";
        }
    }
}
